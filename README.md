# Frosty Targets – 3AHMNS

Unity-Version: **6000.3.24f1**. Projekt: Frosty Targets.

## Projekt öffnen
1. Unity Hub öffnen, **Add project from disk** wählen und diesen Ordner auswählen.
2. Unity **6000.3.24f1** verwenden und den ersten Paketimport abwarten.
3. Szene `Assets/MyGame/Scenes/ShootingScene.unity` öffnen, **Play** drücken.
4. `Assets/MyGame/Scripts/GameManager.cs` und `Target.cs` untersuchen.

## Hinweis bei `UnityEngine.UI` / `Text`-Fehlern
Das Paket **Unity UI (uGUI)** ist unter `Packages/manifest.json` als `com.unity.ugui` eingetragen. Falls trotzdem CS0234 oder CS0246 erscheint: `Window > Package Management > Package Manager` öffnen und unter **In Project** prüfen, ob Unity UI geladen ist. Im Paketmanager **Refresh/Resolve** ausführen; gegebenenfalls Unity schließen und den Ordner `Library` löschen, dann erneut öffnen. Nicht die `using UnityEngine.UI`-Zeile entfernen: sie wird für die vorhandene Punkteanzeige gebraucht.

## Unterricht
Das vorhandene Spawning, der Score und der Sieg bei zehn Treffern sind **Ausgangscode**. Schüler:innen erweitern diese Mechaniken anhand der GitHub-Issues. Der Erstimport ist eine Ausgangsversion; keine Aufgaben sind vorweg implementiert.

## Erzeugen → Anklicken → Punkte → Spielende

Erzeugen: Der GameManager erzeugt jede Sekunde ein neues Ziel an einer zufälligen Position.
Anklicken: Der Spieler klickt mit der linken Maustaste auf ein Ziel.
Punkte: Bei einem Treffer wird das Ziel entfernt und der Punktestand um eins erhöht.
Spielende: Sobald 10 Punkte erreicht sind, erscheint das Siegesbild und es werden keine weiteren Ziele erzeugt.

## GameManager.cs

1. Start()
Wird einmal beim Starten des Spiels ausgeführt. Mit InvokeRepeating("Spawn", 1f, 1f) wird festgelegt, dass nach einer Sekunde das erste Ziel erzeugt wird. Danach wird die Methode Spawn() jede weitere Sekunde aufgerufen.

2. Update()
Wird kontinuierlich während des Spiels ausgeführt.
Überprüft, ob win auf true gesetzt wurde. Falls ja, wird mit CancelInvoke("Spawn") das weitere Erzeugen von Zielen gestoppt.
Überprüft, ob die linke Maustaste gedrückt wurde. Falls ja, wird der AudioSource abgespielt, um ein Schussgeräusch wiederzugeben.

3. Spawn()
Erzeugt ein neues Ziel an einer zufälligen Position.
Die X-Position wird mit Random.Range(-365f, 365f) bestimmt.
Die Y-Position wird mit Random.Range(-202f, 202f) bestimmt.
Instantiate() erstellt eine Kopie des Ziel-Prefabs als Kindobjekt von parentOfTargets.
Mit transform.localPosition wird die zufällige Position relativ zum übergeordneten Objekt gesetzt.

4. IncrementScore()
Wird von der Klasse Target aufgerufen, wenn ein Ziel angeklickt wird.
Erhöht den Punktestand um eins.
Aktualisiert die Punkteanzeige über scoreText.text.
Sobald der Punktestand mindestens 10 beträgt, wird win auf true gesetzt und das Siegesbild über winSprite.SetActive(true) eingeblendet.

## Target.cs
Die Klasse Target verwaltet das Verhalten der einzelnen Ziele und die Reaktion auf Mausklicks.
1. Start()
Wird beim Erzeugen eines Ziels ausgeführt.
Mit GameObject.Find("GameManager") wird das GameObject mit dem Namen GameManager in der Szene gesucht.
Mit GetComponent<GameManager>() wird die GameManager-Komponente abgerufen und als Referenz gespeichert.
Mit Destroy(gameObject, 2f) wird festgelegt, dass das Ziel nach zwei Sekunden automatisch zerstört wird, falls es nicht vorher angeklickt wurde.
2. OnMouseDown()
Wird aufgerufen, wenn der Spieler auf das Ziel klickt.
Ruft gameManager.IncrementScore() auf, um den Punktestand zu erhöhen.
Mit Destroy(gameObject) wird das angeklickte Ziel sofort zerstört.

## Zufallsposition, Punkteanzeige und Siegbedingung

1. Zufallsposition: Jedes Ziel wird innerhalb eines festgelegten X- und Y-Bereichs zufällig positioniert.
2. Punkteanzeige: Der Punktestand wird in der Variable score gespeichert und über das UI-Textfeld scoreText angezeigt.
3. Siegbedingung: Bei 10 oder mehr Punkten wird win auf true gesetzt. Das Siegesbild wird eingeblendet und das weitere Spawnen von Zielen gestoppt.

## Bedeutung von Destroy(gameObject, 2f)
Der Befehl zerstört das aktuelle GameObject nach einer Verzögerung von zwei Sekunden.
Das bedeutet, dass jedes Ziel maximal zwei Sekunden sichtbar bleibt. Wird es vorher angeklickt, wird es durch Destroy(gameObject) sofort entfernt.

## Asset-Quellen und Lizenzhinweise
Die Asset Quellen sind ChatGPT generierte Bilder und Google Free Pictures. Das Script selbst wurde teilweise mit der integrierten VisualStudioCode KI modifiziert.