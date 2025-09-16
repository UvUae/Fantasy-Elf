using System;
using Common;
using Common.Data;
using Common.Utils;
using GameServer.Entities;
using GameServer.Models;

namespace GameServer.Managers
{
    class Spawner
    {
        public SpawnRuleDefine Define { get; set; }
        private Map Map;
        /// <summary>
        /// 刷新时间
        /// </summary>
        //private float spawnTime = 0;
        /// <summary>
        /// 消失时间
        /// </summary>
        private float unSpawnTime = 0;

        private bool spawned = false;

        private SpawnPointDefine spawnPoint = null;
        //public Creature mon;

        public Spawner(SpawnRuleDefine define, Map map)
        {
            this.Define = define;
            this.Map = map;

            if (DataManager.Instance.SpawnPoints.ContainsKey(this.Map.ID))
            {
                if (DataManager.Instance.SpawnPoints[this.Map.ID].ContainsKey(this.Define.SpawnPoint))
                {
                    spawnPoint = DataManager.Instance.SpawnPoints[this.Map.ID][this.Define.SpawnPoint];
                }
                else
                {
                    Log.ErrorFormat("SpawmRule[{0}] SpawnPoint[{1}] not existed", this.Define.ID, this.Define.SpawnPoint);
                }
            }
        }

        public void Update()
        {
            if (this.Define.SpawnPeriod <= 0)
            {
                if (!this.spawned) this.spawn();
            }
            else
            {
                //if (this.spawned && this.mon != null && this.mon.IsDeath)
                //{
                //    this.unSpawnTime = Time.time;
                //    this.spawned = false;
                //}
                if (this.CanSpawn())
                {
                    this.spawn();
                }
            }
        }

        bool CanSpawn()
        {
            if (this.spawned)
                return false;
            if (this.unSpawnTime + this.Define.SpawnPeriod > Time.time)
                return false;

            return true;
        }

        private void spawn()
        {
            this.spawned = true;
            Log.InfoFormat("Map[{0}]Spawn[{1}:Mon:{2},Lv:{3}] At Point:{4}", this.Define.MapID, this.Define.ID, this.Define.SpawnMonID, this.Define.SpawnLevel, this.Define.SpawnPoint);
            this.Map.MonsterManager.Create(this.Define.SpawnMonID, this.Define.SpawnLevel, this.spawnPoint.Position, this.spawnPoint.Direction);
        }
    }
}