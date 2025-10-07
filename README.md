# HMI Wafer Handling System
Eine einfache WPF-Anwendung zur Simulation eines **Wafer-Handling-Systems** mit zwei Load Ports und einem Roboterarm.  
Erstellt als Beispielaufgabe im Rahmen einer Bewerbungsaufgabe.

## Projektbeschreibung
In einer Halbleiterfertigung werden Wafer über einen Roboter zwischen zwei Load Ports transferiert.  
Diese Anwendung visualisiert und simuliert diesen Prozess.

### Hauptfunktionen

- **Visualisierung**
    - Anzeige, welche Slots in den Load Ports leer (grün) oder belegt (rot) sind
    - Animation des Roboterarms bei Bewegung zwischen LP1 und LP2
- **Bedienfunktionen**
    - **Start**: startet den automatischen Prozess der Wafer von LP1 nach LP2
    - **Pause**: stoppt den Prozess sofort; aktuelle Zustände bleiben bestehen
- **Features**
    - Log-Liste mit Zeitstempeln aller Transfers
    - Einstellbare Transfergeschwindigkeit (Robot Speed, Handling Delay)

## Klassenstruktur
| Klasse                              | Aufgabe                                                                                     |
| :---------------------------------- | :------------------------------------------------------------------------------------------ |
| **LoadPort**                        | Repräsentiert eine Kassette mit 25 Wafer-Slots (belegt/frei)                                |
| **Robot**                           | Steuert den Roboterarm (Position, Waferaufnahme, -ablage)                                   |
| **MainViewModel**                   | Enthält die Anwendungslogik, steuert Roboter, Ports und UI-Status                           |
| **RelayCommand**                    | Allgemeine MVVM-Hilfsklasse für Commands (z. B. Start- und Pause-Button)                    |
| **BoolToColorConverter**            | Wandelt `bool`-Werte der Slots (`true` = belegt / `false` = leer) in Farben für die UI um   |

## Benutzeroberfläche
<img width="1109" height="616" alt="image" src="https://github.com/user-attachments/assets/9733280e-eb31-48c3-96e9-ead23b43e0a9" />
