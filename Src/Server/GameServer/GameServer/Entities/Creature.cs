using Common;
using Common.Battle;
using Common.Data;
using GameServer.AOI;
using GameServer.Battle;
using GameServer.Core;
using GameServer.Managers;
using GameServer.Models;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameServer.Entities
{
    class Creature : Entity
    {

        public int Id { get; set; }
        public string Name { get { return this.Info.Name; } }

        public NCharacterInfo Info;
        public CharacterDefine Define;

        public Attributes Attributes;
        public SkillManager SkillMgr;
        public BuffManager BuffMgr;
        public EffectManager EffectMgr;
        public Map Map;
        public Map lastMap;
        public NEntity lastMapEntity;

        public bool IsDeath = false;

        public BattleState BattleState = BattleState.Idle;
        public CharacterState State = CharacterState.Idle;
        public BattleCamp BattleCamp;

        private float BattleStartTime;
        public bool isBattle = false;
        public bool IsBattle
        {
            get { return this.isBattle; }
            set
            {
                this.isBattle = value;
                if (this.isBattle) this.BattleStartTime = Time.time;
            }
        }

        

        public Creature(CharacterType type, int configId, int level, Vector3Int pos, Vector3Int dir) :
           base(pos, dir)
        {
            this.Define = DataManager.Instance.Characters[configId];

            this.Info = new NCharacterInfo();
            this.Info.Type = type;
            this.Info.Level = level;
            this.Info.ConfigId = configId;
            this.Info.Entity = this.EntityData;
            this.Info.EntityId = this.entityId;
            this.Info.Name = this.Define.Name;
            this.InitSkills();
            this.InitBuffs();

            this.Attributes = new Attributes();
        }

        public virtual void OnEnterMap(Map map)
        {
            this.Map = map;
        }

        public void OnLeaveMap(Map map)
        {
            this.Map = null;
        }

        internal int Distance(Creature target)
        {
            return (int)Vector3Int.Distance(this.Position, target.Position);
        }

        internal int Distance(Vector3Int position)
        {
            return (int)Vector3Int.Distance(this.Position, position);
        }

        internal void DoDamage(NDamageInfo damage, Creature source)
        {
            this.BattleState = BattleState.InBattle;
            this.Attributes.HP -= damage.Damage;          
            if (this.Attributes.HP < 0)
            {
                this.IsDeath = true;
                damage.WillDead = true;
                if (this.Info.Type == CharacterType.Monster)
                {
                    source.SubmitQuestTarget(this);
                    this.OnDie();
                }    
            }
            this.OnDamage(damage, source);
            Log.InfoFormat("Cerature:{0} Hp:{1} IsDeath:{2}", this.Name, this.Attributes.HP, this.IsDeath);
        }

        public virtual void OnDie()
        {
        }

        public virtual void SubmitQuestTarget(Creature creature)
        {
        }

        void InitSkills()
        {
            SkillMgr = new SkillManager(this);
            this.Info.Skills.AddRange(this.SkillMgr.Infos);
        }

        private void InitBuffs()
        {
            BuffMgr = new BuffManager(this);
            EffectMgr = new EffectManager(this);
        }

        public virtual List<EquipDefine> GetEquips()
        {
            return null;
        }

        internal void CastSkill(BattleContext context, int skillId)
        {
            Skill skill = this.SkillMgr.GetSkill(skillId);
            context.Result = skill.Cast(context);
            if (context.Result == SkillResult.Ok)
            {
                this.BattleState = BattleState.InBattle;
            }

            if (context.CastSkill == null)
            {
                if (context.Result == SkillResult.Ok)
                {
                    context.CastSkill = new NSkillCastInfo()
                    {
                        casterId = this.entityId,
                        targetId = context.Target.entityId,
                        skillId = skill.Define.ID,
                        Position = new NVector3(),
                        Result = context.Result
                    };
                    context.Battle.AddCastSkillInfo(context.CastSkill);
                }
            }
            else
            {
                context.CastSkill.Result = context.Result;
                context.Battle.AddCastSkillInfo(context.CastSkill);
            }
        }

        public void SkillUpdate()
        {
            this.SkillMgr.Update();
            this.BuffMgr.Update();
        }

        public float recoverTime;
        public override void Update()
        {
            if (this.IsBattle && Time.time - this.BattleStartTime > 180)
            {
                this.IsBattle = false;
            }

            if (!this.IsBattle && this.Speed == 0 && Time.time - this.StopTime > 10 && Time.time - recoverTime > 3)
            {
                if (this.Attributes.HP < this.Attributes.MaxHP)
                {
                    this.Attributes.HP += this.Attributes.MaxHP * 0.05f;
                }
                if (this.Attributes.MP < this.Attributes.MaxMP)
                {
                    this.Attributes.MP += this.Attributes.MaxMP * 0.05f;
                }
                recoverTime = Time.time;
            }
        }

        public void Resurgence()
        {
            this.IsDeath = false;
            this.Attributes.HP = this.Attributes.MaxHP;
            this.Attributes.MP = this.Attributes.MaxHP;
        }

        internal void AddBuff(BattleContext context, BuffDefine buffDefine)
        {
            this.BuffMgr.AddBuff(context, buffDefine);
        }


        protected virtual void OnDamage(NDamageInfo damage, Creature source)
        {
            
        }
    }
}
