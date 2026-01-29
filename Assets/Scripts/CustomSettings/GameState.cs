namespace pixelook
{
    public static class GameState
    {
        public static int _level; 
        private static float _height;
        private static int _pickupsCollected;

        public static bool IsGameRunning { get; set; }
        
        public static bool IsLevelReady { get; set; }
        
        public static bool IsGameOver { get; set; }

        public static int Level
        {
            get => _level;
            set
            {
                _level = value;
                
                EventManager.TriggerEvent(Events.LEVEL_CHANGED);
            }
        }

        public static float Height
        {
            get => _height;
            
            set
            {
                _height = value;
                
                EventManager.TriggerEvent(Events.SCORE_CHANGED);
            }
        }
        
        public static int PickupsCollected
        {
            get => _pickupsCollected;
            set
            {
                _pickupsCollected = value;
                
                EventManager.TriggerEvent(Events.SCORE_CHANGED);
            }
        }
        
        public static int Score => (int) Height + PickupsCollected * 100;
        
        public static void OnApplicationStarted()
        {
            Level = 0;
            Height = 0;
            PickupsCollected = 0;
            
            IsGameRunning = false;
            IsLevelReady = false;
            IsGameOver = false;
        }

        public static void OnGameStarted()
        {
            Level = 0;
            Height = 0;
            PickupsCollected = 0;
            
            IsGameRunning = true;
            IsLevelReady = false;
            IsGameOver = false;
        }
    }
}