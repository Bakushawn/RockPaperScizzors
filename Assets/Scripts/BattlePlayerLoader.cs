using System;
using System.Collections.Generic;
using UnityEngine;

namespace MockBeamBattle
{
    public class PlayerData
    {
        public int id;
        public string playerName;
        public int beamLevel;
        public int turretLevel;
        public string lastUpdateDate;

        public PlayerData(PlayerData playerData)
        {
            this.id = playerData.id;
            this.playerName = playerData.playerName;
            this.beamLevel = playerData.beamLevel;
            this.turretLevel = playerData.turretLevel;
            this.lastUpdateDate = playerData.lastUpdateDate;
        }

        public PlayerData(int id, string playerName, int beamLevel, int turretLevel, DateTime date)
        {
            this.id = id;
            this.playerName = playerName;
            this.beamLevel = beamLevel;
            this.turretLevel = turretLevel;
            this.lastUpdateDate = date.ToShortDateString();
        }
    }

    public class BattlePlayerLoader : MonoBehaviour
    {
        private List<PlayerData> eligiblePlayerDataList = new List<PlayerData>();

        public static BattlePlayerLoader instance;
        protected bool isRealSingleton;

        protected virtual void Awake()
        {
            if (instance == null)
            {
                instance = this;
                isRealSingleton = true;
            }
            else
            {
                Destroy(gameObject);
            }

            CreatePlayers();
        }

        public List<PlayerData> GetEligiblePlayers()
        {
            return eligiblePlayerDataList;
        }

        private void CreatePlayers()
        {
            eligiblePlayerDataList.Add(new PlayerData(1, "Alex J", 8, 0, DateTime.Parse("1/9/2026")));
            eligiblePlayerDataList.Add(new PlayerData(2, "Anthony", 14, 13, DateTime.Parse("11/7/2025")));
            eligiblePlayerDataList.Add(new PlayerData(3, "Bryce", 0, 3, DateTime.Parse("5/4/2025")));
            eligiblePlayerDataList.Add(new PlayerData(5, "Chris", 12, 14, DateTime.Parse("1/9/2026")));
            eligiblePlayerDataList.Add(new PlayerData(7, "Dave", 4, 4, DateTime.Parse("9/13/2025")));
            eligiblePlayerDataList.Add(new PlayerData(10, "Emilee", 8, 0, DateTime.Parse("1/9/2026")));
            eligiblePlayerDataList.Add(new PlayerData(11, "Erik", 12, 5, DateTime.Parse("1/9/2026")));
            eligiblePlayerDataList.Add(new PlayerData(12, "Ian", 2, 2, DateTime.Parse("11/7/2025")));
            eligiblePlayerDataList.Add(new PlayerData(13, "Jason", 0, 9, DateTime.Parse("1/9/2026")));
            eligiblePlayerDataList.Add(new PlayerData(14, "Jeremy", 1, 0, DateTime.Parse("11/8/2024")));
            eligiblePlayerDataList.Add(new PlayerData(15, "Jimmy", 3, 6, DateTime.Parse("1/9/2026")));
            eligiblePlayerDataList.Add(new PlayerData(18, "Noah", 16, 17, DateTime.Parse("1/9/2026")));
            eligiblePlayerDataList.Add(new PlayerData(19, "Randy", 16, 3, DateTime.Parse("1/9/2026")));
            eligiblePlayerDataList.Add(new PlayerData(22, "Zavier", 1, 2, DateTime.Parse("11/8/2024")));
            eligiblePlayerDataList.Add(new PlayerData(23, "Calvin", 18, 18, DateTime.Parse("1/10/2026")));
            eligiblePlayerDataList.Add(new PlayerData(24, "Emily", 0, 3, DateTime.Parse("1/11/2025")));
            eligiblePlayerDataList.Add(new PlayerData(27, "Salomon", 3, 2, DateTime.Parse("11/7/2025")));
            eligiblePlayerDataList.Add(new PlayerData(36, "Hunter", 3, 1, DateTime.Parse("11/7/2025")));
            eligiblePlayerDataList.Add(new PlayerData(40, "Ellie", 1, 5, DateTime.Parse("1/9/2026")));
            eligiblePlayerDataList.Add(new PlayerData(44, "Ryan", 1, 0, DateTime.Parse("2/8/2025")));
            eligiblePlayerDataList.Add(new PlayerData(49, "Rolando", 0, 5, DateTime.Parse("10/11/2025")));
            eligiblePlayerDataList.Add(new PlayerData(51, "Shawn", 1, 2, DateTime.Parse("9/13/2025")));
            eligiblePlayerDataList.Add(new PlayerData(54, "Daniel", 4, 5, DateTime.Parse("11/7/2025")));
            eligiblePlayerDataList.Add(new PlayerData(55, "Dillon", 2, 2, DateTime.Parse("7/12/2025")));
            eligiblePlayerDataList.Add(new PlayerData(56, "Evan", 0, 7, DateTime.Parse("1/9/2026")));
            eligiblePlayerDataList.Add(new PlayerData(61, "Malec", 0, 1, DateTime.Parse("9/13/2025")));
            eligiblePlayerDataList.Add(new PlayerData(62, "Shawn M", 0, 2, DateTime.Parse("11/8/2025")));
            eligiblePlayerDataList.Add(new PlayerData(64, "Ben", 1, 1, DateTime.Parse("12/13/2025")));
            eligiblePlayerDataList.Add(new PlayerData(66, "Ethan", 2, 2, DateTime.Parse("1/9/2026")));
        }
    }
}
