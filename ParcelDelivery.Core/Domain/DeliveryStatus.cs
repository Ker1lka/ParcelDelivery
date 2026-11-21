namespace ParcelDelivery.Core.Domain;

/// <summary>Стан відправлення.</summary>
public enum DeliveryStatus
{
    New = 0,
    Accepted = 1,
    Dispatched = 2,
    Delivered = 3,
    Cancelled = 4,
}
