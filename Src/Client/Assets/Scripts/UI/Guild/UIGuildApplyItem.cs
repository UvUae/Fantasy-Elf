using Services;
using SkillBridge.Message;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIGuildApplyItem : ListView.ListViewItem
{
    public TMP_Text nickname;
    public TMP_Text level;
    public TMP_Text @class;

    public NGuildApplyInfo Info;

    public void SetItemInfo(NGuildApplyInfo info)
    {
        this.Info = info;
        if (this.nickname.text != null) this.nickname.text = this.Info.Name;
        if (this.level.text != null) this.level.text = this.Info.Level.ToString();
        if (this.@class.text != null) this.@class.text = this.Info.Class.ToString();
    }

    public void OnAccept()
    {
        MessageBox.Show(string.Format("要通过【{0}】的公会申请吗？", this.Info.Name), "审批申请", MessageBoxType.Confirm, "同意加入", "取消").OnYes = () =>
        {
            GuildService.Instance.SendGuildJoinApply(true, this.Info);
        };
    }

    public void OnDecline()
    {
        MessageBox.Show(string.Format("要拒绝【{0}】的公会申请吗？", this.Info.Name), "审批申请", MessageBoxType.Confirm, "拒绝加入", "取消").OnYes = () =>
        {
            GuildService.Instance.SendGuildJoinApply(false, this.Info);
        };
    }
}
