# Communication Checker

.NET Console aplikacija skirta tikrinti komunikaciją tarp kompiuterio ir RS-232/COM įrenginių.

## Funkcijos

- COM porto pasirinkimas
- Baud rate pasirinkimas
- Periodinis įrenginio statuso tikrinimas
- Ryšio nutrūkimo aptikimas
- Automatinis ryšio atstatymo bandymas

## Testuota su

- Citizen S310 Receipt Printer
- RS-232 COM komunikacija

## Reikalavimai

- Windows
- .NET 8+
- System.IO.Ports

## Veikimas

Programa:
1. Prisijungia prie pasirinkto COM porto.
2. Siunčia statuso užklausą.
3. Laukia įrenginio atsakymo.
4. Rodo komunikacijos būseną konsolėje.
