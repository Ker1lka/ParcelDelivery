# ParcelDelivery

Навчальний проєкт з дисципліни «Конструювання програмного забезпечення». Варіант № 5: облік і доставка посилок.

## Склад рішення

- `ParcelDelivery.Core` — логіка предметної області та доменні сутності (`Customer`, `Parcel`, `Delivery`, `DeliveryLine`, `DeliveryStatus`) (бібліотека класів)
- `ParcelDelivery.App` — консольний застосунок для демонстрації сценаріїв роботи та підрахунку вартості доставки з урахуванням `deliveryPay` (введення, виведення)

## Вимоги

- .NET SDK 8.0 або новіший
- Git

## Складання та запуск

```bash
dotnet build
dotnet run --project ParcelDelivery.App

## Стандарт кодування
Правила описано у файлі CODING_STANDARD.md і закріплено
в .editorconfig. Перевірка: dotnet format --verify-no-changes

## Автор
Зирянов Кирило, 472