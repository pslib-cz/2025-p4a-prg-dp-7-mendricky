# Auction System - Observer Design Pattern

Tento projekt demonstruje implementaci návrhového vzoru **Observer** (Pozorovatel) v jazyce C# pro prostředí .NET.

## Zadání

Programuje jádro aukčního systému, kde existuje dražený předmět a proměnlivý počet zájemců, kteří musí být okamžitě informováni o každé změně jeho ceny. Předmět nesmí být závislý na konkrétních třídách zájemců (komunikace přes rozhraní). Systém umožňuje dynamické přihlašování a odhlašování odběratelů za běhu.

## Struktura

- `IAuctionObserver`: Rozhraní pro všechny zájemce (odběratele).
- `AuctionItem`: Subjekt, který drží informaci o ceně a spravuje seznam zájemců.
- `Bidder`: Konkrétní implementace zájemce, který reaguje na změnu ceny.
