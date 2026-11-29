namespace ParcelDelivery.Domain;

/// <summary>Статус доставки відправлення.</summary>
public enum DeliveryStatus
{
    /// <summary>Нове відправлення.</summary>
    New,

    /// <summary>Прийняте відправлення.</summary>
    Accepted,

    /// <summary>Передане у відправку.</summary>
    Dispatched,

    /// <summary>Доставлене відправлення.</summary>
    Delivered,

    /// <summary>Скасоване відправлення.</summary>
    Cancelled
}
