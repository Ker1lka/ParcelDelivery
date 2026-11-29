using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using ParcelDelivery.Core.Legacy;
using ParcelDelivery.Domain;
using Xunit;

namespace ParcelDelivery.Tests;

/// <summary>
/// Характеризаційні тести для перевірки незмінності поведінки <see cref="LegacyProcessor.Process"/>.
/// </summary>
[SuppressMessage("Naming", "CA1707:Identifiers should not contain underscores", Justification = "Characterization test names")]
public class LegacyProcessorTests
{
    /// <summary>
    /// Перевіряє розрахунок суми та перехід у стан Paid для постійного клієнта.
    /// </summary>
    [Fact]
    public void Process_RegularClient_Returns1292()
    {
        List<OrderLine> lines = new()
        {
            new OrderLine { Sku = "A1", Quantity = 12, UnitPrice = 100m },
            new OrderLine { Sku = "B2", Quantity = 1, UnitPrice = 250m },
        };

        decimal total = LegacyProcessor.Process(
            1,
            "Іваненко",
            "i@ex.com",
            true,
            lines,
            new DateOnly(2026, 3, 10),
            string.Empty,
            DeliveryStatus.New,
            false,
            60m,
            out DocumentStatus next);

        Assert.Equal(1292.70m, total);
        Assert.Equal(DeliveryStatus.Paid, next);
    }
/// <summary>
/// Перевіряє розрахунок суми та перехід у стан Paid для постійного клієнта через <see cref="TotalRequest"/>.
/// </summary>
[Fact]
public void Calculate_RegularClient_Returns1292()
{
    TotalRequest request = new(
        DocumentId: 1,
        Client: new ClientInfo("Іваненко", "i@ex.com", true),
        Lines: new List<OrderLine>
        {
            new() { Sku = "A1", Quantity = 12, UnitPrice = 100m },
            new() { Sku = "B2", Quantity = 1, UnitPrice = 250m },
        },
        CreatedAt: new DateOnly(2026, 3, 10),
        CouponCode: null,
        Status: DocumentStatus.New,
        DeliveryPrice: 60m);

    TotalResult result = DocumentTotalCalculator.Calculate(request);

    Assert.Equal(1292.70m, result.Total);
    Assert.Equal(DeliveryStatus.Paid, result.Status);
}
    /// <summary>
    /// Перевіряє додавання вартості доставки та перехід у стан Shipped для малого замовлення.
    /// </summary>
    [Fact]
    public void Process_SmallOrder_AddsDelivery()
    {
        List<OrderLine> lines = new()
        {
            new OrderLine { Sku = "A1", Quantity = 2, UnitPrice = 200m },
        };

        decimal total = LegacyProcessor.Process(
            2,
            "Петренко",
            "p@ex.com",
            false,
            lines,
            new DateOnly(2026, 3, 10),
            "SALE10",
            DeliveryStatus.Paid,
            false,
            60m,
            out DocumentStatus next);

        Assert.Equal(420m, total);
        Assert.Equal(DeliveryStatus.Shipped, next);
    }

    /// <summary>
    /// Перевіряє виняток за порожнього списку позицій.
    /// </summary>
    [Fact]
    public void Process_NoLines_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            LegacyProcessor.Process(
                3,
                "Коваль",
                "k@ex.com",
                false,
                new List<OrderLine>(),
                new DateOnly(2026, 3, 10),
                string.Empty,
                DeliveryStatus.New,
                false,
                60m,
                out _));
    }
}