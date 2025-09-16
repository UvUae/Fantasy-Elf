using Common;
using Common.Data;
using GameServer.Entities;
using GameServer.Models;
using GameServer.Services;
using Network;
using SkillBridge.Message;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace GameServer.Managers
{
    class EquipManager : Singleton<EquipManager>
    {
        public Result EquipItem(NetConnection<NetSession> sender, int slot, int itemId, bool isEquip)
        {
            Character character = sender.Session.Character;
            if (!character.ItemManager.Items.ContainsKey(itemId))
                return Result.Failed;

            character.Data.Equips = UpdateEquip(character.Data.Equips, slot, itemId, isEquip);
            
            DBService.Instance.Save();
            return Result.Success;
        }

        unsafe byte[] UpdateEquip(byte[] equipData, int slot, int itemId, bool isEquip)
        {
            byte[] EquipData = new byte[32];
            fixed (byte* pt = equipData)
            {
                int* slotid = (int*)(pt + slot * sizeof(int));
                if (isEquip)
                    *slotid = itemId;
                else
                    *slotid = 0;
            }
            for (int i = 0; i < 32; i++)
            {
                EquipData[i] = equipData[i];
            }
            return EquipData;
        }

        unsafe public List<EquipDefine> GetEquipDefines(byte[] equips)
        {
            List<EquipDefine> ed = new List<EquipDefine>();
            fixed (byte* pt = equips)
            {
                
                for (int i = 0; i < (int)EquipSlot.SlotMax; i++)
                {
                    int equipId = *(int*)(pt + i * sizeof(int));
                    if (equipId > 0)
                    {
                        if (DataManager.Instance.Equips.TryGetValue(equipId, out EquipDefine equip))
                        {
                            ed.Add(equip);
                        }
                    }
                }
                
            } 
            return ed;
        }
    }
}