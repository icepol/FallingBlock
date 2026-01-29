namespace pixelook
{
    public static class Events
    {
        // level progression events
        public const string RESTART_GAME = "RestartGame";
        public const string PRE_GAME_STARTED = "PreGameStarted";
        public const string GAME_STARTED = "GameStarted";
        public const string POST_GAME_STARTED = "PostGameStarted";
        public const string LEVEL_STARTED = "LevelStarted";
        public const string GAME_OVER = "GameOver";
        
        public const string PLAYER_JUMPED = "PlayerJumped";
        public const string PLAYER_DIED = "PlayerDied";
        
        public const string PICKUP_COLLECTED = "PickupCollected";
        
        public const string SCORE_CHANGED = "ScoreChanged";
        public const string LEVEL_CHANGED = "LevelChanged";

        // settings events
        public const string MUSIC_SETTINGS_CHANGED = "MusicSettingsChanged";
    }
}