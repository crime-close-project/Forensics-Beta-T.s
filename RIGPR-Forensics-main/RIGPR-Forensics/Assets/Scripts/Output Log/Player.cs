using UnityEngine;

public class Player
{
    GameObject player;
        public float playerX;
        public float playerZ;
        public string currentlocator;
        public float timestampenter;
        public float timestampexit;

        public Player(GameObject player, float playerX, float playerZ, string currentlocator, float timestampenter, float timestampexit)
        {
            this.player = player;
            this.playerX = playerX;
            this.playerZ = playerZ;
            this.currentlocator = currentlocator;
            this.timestampenter = timestampenter;
            this.timestampexit = timestampexit;
        }
}
