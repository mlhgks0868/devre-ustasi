namespace DevreUstasi.Core.Models
{
    public class TutorialStep
    {
        public string Text { get; set; }
        public int X { get; set; } = -1;        // Vurgulanacak hücre; -1 = yok
        public int Y { get; set; } = -1;
        public bool WaitForRotate { get; set; } // true: oyuncu o parçayı döndürünce ilerler
        public bool HasTarget => X >= 0 && Y >= 0;
    }
}