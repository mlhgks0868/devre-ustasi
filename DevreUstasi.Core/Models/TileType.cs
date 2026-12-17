namespace DevreUstasi.Core.Models
{
    public enum TileType
    {
        Empty,        // Boş hücre
        Straight,     // Düz kablo  │
        Corner,       // Köşe       └
        TJunction,    // T bağlantı ├
        Cross,        // Artı       ┼
        Battery,      // Pil: akımın kaynağı
        Lamp,         // Lamba: hedef
        ShortCircuit  // Tuzak: akım ulaşırsa kısa devre
    }
}