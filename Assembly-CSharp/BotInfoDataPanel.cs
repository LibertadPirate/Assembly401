using System;
using System.Text;
using EFT;
using UnityEngine;

// Token: 0x020007F6 RID: 2038
public class BotInfoDataPanel : MonoBehaviour
{
	// Token: 0x17000A5F RID: 2655
	// (get) Token: 0x06004301 RID: 17153 RVA: 0x003777E8 File Offset: 0x003759E8
	public RectTransform RectTransform
	{
		get
		{
			RectTransform result;
			if ((result = this.rectTransform_0) == null)
			{
				result = (this.rectTransform_0 = base.transform.RectTransform());
			}
			return result;
		}
	}

	// Token: 0x06004302 RID: 17154 RVA: 0x00377814 File Offset: 0x00375A14
	public void UpdateData(ActorDataStruct actorData, EBotInfoMode mode, bool showHint)
	{
		string text;
		try
		{
			text = this.GetInfoText(actorData, mode, showHint);
		}
		catch (Exception)
		{
			text = "error";
		}
		this.TextPanel.UpdateText(text);
	}

	// Token: 0x06004303 RID: 17155 RVA: 0x00377854 File Offset: 0x00375A54
	public string GetInfoText(ActorDataStruct botData, EBotInfoMode mode, bool showHints)
	{
		switch (mode)
		{
		case EBotInfoMode.Behaviour:
			return this.method_6(botData, showHints);
		case EBotInfoMode.BattleState:
			return this.method_7(botData, showHints);
		case EBotInfoMode.Health:
			return this.method_8(botData);
		case EBotInfoMode.Specials:
			return this.method_5(botData, showHints);
		case EBotInfoMode.Custom:
			return this.method_4(botData, showHints);
		case EBotInfoMode.TargetVisibility:
			return this.method_0(botData, showHints);
		}
		return null;
	}

	// Token: 0x06004304 RID: 17156 RVA: 0x001A44BD File Offset: 0x001A26BD
	public string method_0(ActorDataStruct botData, bool showHints)
	{
		return new StringBuilder().ToString();
	}

	// Token: 0x06004305 RID: 17157 RVA: 0x003778BC File Offset: 0x00375ABC
	public string method_1(ActorDataStruct actorDataStruct)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(string.Format("Point:{0}", actorDataStruct.BotData.PatrolPointStatus));
		stringBuilder.AppendLine(string.Format("Way:{0}", actorDataStruct.BotData.PatrolWayStatus));
		return stringBuilder.ToString();
	}

	// Token: 0x06004306 RID: 17158 RVA: 0x001A44C9 File Offset: 0x001A26C9
	public string method_2(bool val)
	{
		if (!val)
		{
			return "";
		}
		return "(BL)";
	}

	// Token: 0x06004307 RID: 17159 RVA: 0x001A44D9 File Offset: 0x001A26D9
	public string method_3(bool val)
	{
		if (!val)
		{
			return "";
		}
		return "(Broken)";
	}

	// Token: 0x06004308 RID: 17160 RVA: 0x00377918 File Offset: 0x00375B18
	public string method_4(ActorDataStruct actorDataStruct, bool showLabels)
	{
		BotDataStruct botData = actorDataStruct.BotData;
		this.stringBuilder_0.Clear();
		this.stringBuilder_0.AppendLabeledValue("Layer", botData.LayerName, this.string_0, this.string_0, showLabels);
		this.stringBuilder_0.AppendLine(string.IsNullOrEmpty(botData.CustomData) ? "No Custom Data" : botData.CustomData);
		return this.stringBuilder_0.ToString();
	}

	// Token: 0x06004309 RID: 17161 RVA: 0x0037798C File Offset: 0x00375B8C
	public string method_5(ActorDataStruct actorDataStruct, bool showLabels)
	{
		BotDataStruct botData = actorDataStruct.BotData;
		this.stringBuilder_0.Clear();
		StringBuilder builder = this.stringBuilder_0;
		if (actorDataStruct.ProfileId.Length > 12)
		{
			builder.AppendLabeledValue("Id", actorDataStruct.ProfileId.Substring(0, 12), Color.white, Color.white, showLabels);
			if (actorDataStruct.ProfileId.Length <= 24)
			{
				builder.AppendLabeledValue("", actorDataStruct.ProfileId.Substring(12), Color.white, Color.white, false);
			}
			else
			{
				builder.AppendLabeledValue("", actorDataStruct.ProfileId.Substring(12, 12), Color.white, Color.white, false);
				builder.AppendLabeledValue("", actorDataStruct.ProfileId.Substring(24), Color.white, Color.white, false);
			}
		}
		this.stringBuilder_0.AppendLabeledValue("WeapSpawn", botData.IsInSpawnWeapon.ToString(), Color.white, Color.white, showLabels);
		this.stringBuilder_0.AppendLabeledValue("AxeEnemy", botData.HaveAxeEnemy.ToString(), Color.white, Color.white, showLabels);
		WildSpawnType botRole = (WildSpawnType)botData.BotRole;
		string str = botRole.ToString();
		string str2 = "_";
		BotDifficulty botDifficulty = (BotDifficulty)botData.BotDifficulty;
		string data = str + str2 + botDifficulty.ToString();
		this.stringBuilder_0.AppendLabeledValue("Role", data, Color.white, Color.white, showLabels);
		this.stringBuilder_0.AppendLabeledValue("State", botData.PlayerState.ToString(), Color.white, Color.white, showLabels);
		this.stringBuilder_0.AppendLabeledValue("PoseLvl", botData.PoseLevel.ToString("0.00"), Color.white, Color.white, showLabels);
		this.stringBuilder_0.AppendLabeledValue("IsLay", botData.IsLay.ToString(), Color.white, Color.white, showLabels);
		this.stringBuilder_0.AppendLabeledValue("IsInPronePos", botData.IsInPronePos.ToString(), Color.white, Color.white, showLabels);
		string data2;
		try
		{
			data2 = actorDataStruct.PlayerOwner.CurrentStataName.ToString();
		}
		catch (Exception)
		{
			data2 = "no data";
		}
		this.stringBuilder_0.AppendLabeledValue("StateLc", data2, Color.white, Color.white, showLabels);
		this.stringBuilder_0.AppendLabeledValue("Shoot", actorDataStruct.BotData.ToString(), Color.white, Color.white, showLabels);
		return this.stringBuilder_0.ToString();
	}

	// Token: 0x0600430A RID: 17162 RVA: 0x00377C3C File Offset: 0x00375E3C
	public string method_6(ActorDataStruct actorDataStruct, bool showLabels)
	{
		BotDataStruct botData = actorDataStruct.BotData;
		this.stringBuilder_0.Clear();
		string strategyName = botData.StrategyName;
		this.stringBuilder_0.AppendLabeledValue("Id, Strategy", string.Format("{0} {1}", botData.Id, strategyName), Color.white, Color.white, showLabels);
		this.stringBuilder_0.AppendLabeledValue("Layer", botData.LayerName, Color.yellow, Color.yellow, showLabels);
		string data = (botData.NodeRepeats > 10) ? string.Format("{0}_{1}", botData.NodeName, botData.NodeRepeats) : (botData.NodeName ?? "");
		this.stringBuilder_0.AppendLabeledValue("Node", data, Color.white, Color.white, showLabels);
		this.stringBuilder_0.AppendLabeledValue("EnterBy", botData.Reason, this.string_1, this.string_1, showLabels);
		if (!string.IsNullOrEmpty(botData.PrevNodeName))
		{
			this.stringBuilder_0.AppendLabeledValue("PrevNode", botData.PrevNodeName, this.string_0, this.string_0, showLabels);
			this.stringBuilder_0.AppendLabeledValue("ExitBy", botData.PrevNodeExitReason, this.string_0, this.string_0, showLabels);
		}
		this.stringBuilder_0.AppendLabeledValue("Group", actorDataStruct.BotData.GroupId, Color.white, Color.white, showLabels);
		return this.stringBuilder_0.ToString();
	}

	// Token: 0x0600430B RID: 17163 RVA: 0x00377DB0 File Offset: 0x00375FB0
	public string method_7(ActorDataStruct actorDataStruct, bool showLabels)
	{
		BotDataStruct botData = actorDataStruct.BotData;
		this.stringBuilder_0.Clear();
		string result;
		try
		{
			if (actorDataStruct.PlayerOwner != null)
			{
				this.stringBuilder_0.AppendLabeledValue("Hits", botData.HitsOnMe.ToString() + "/" + botData.ShootsOnMe.ToString(), Color.white, Color.white, showLabels);
				this.stringBuilder_0.AppendLabeledValue("Reloading", botData.Reloading.ToString(), Color.white, Color.white, showLabels);
				this.stringBuilder_0.AppendLabeledValue("CoverId", botData.CoverIndex.ToString(), Color.white, Color.white, showLabels);
				goto IL_C2;
			}
			result = "no battle data";
		}
		catch (Exception)
		{
			Debug.LogError("Debug panel firearms error");
			goto IL_C2;
		}
		return result;
		IL_C2:
		return this.stringBuilder_0.ToString();
	}

	// Token: 0x0600430C RID: 17164 RVA: 0x00377E9C File Offset: 0x0037609C
	public string method_8(ActorDataStruct actorDataStruct)
	{
		GStruct17 heathsData = actorDataStruct.HeathsData;
		this.stringBuilder_0.Clear();
		this.stringBuilder_0.AppendLabeledValue("Head", heathsData.HealthHead.ToString() + this.method_2(heathsData.HealthHeadBL) + this.method_3(heathsData.HealthHeadBroken), Color.white, Color.white, true);
		this.stringBuilder_0.AppendLabeledValue("Chest", heathsData.HealthBody.ToString() + this.method_2(heathsData.HealthBodyBL) + this.method_3(heathsData.HealthHeadBroken), Color.white, Color.white, true);
		this.stringBuilder_0.AppendLabeledValue("Stomach", heathsData.HealthStomach.ToString() + this.method_2(heathsData.HealthStomachBL), Color.white, Color.white, true);
		this.stringBuilder_0.AppendLabeledValue("Arms", string.Concat(new string[]
		{
			heathsData.HealthLeftArm.ToString(),
			this.method_2(heathsData.HealthLeftArmBL),
			this.method_3(heathsData.HealthLeftArmBroken),
			" ",
			heathsData.HealthRightArm.ToString(),
			this.method_2(heathsData.HealthRightArmBL),
			this.method_3(heathsData.HealthRightArmBroken)
		}), Color.white, Color.white, true);
		this.stringBuilder_0.AppendLabeledValue("Legs", string.Concat(new string[]
		{
			heathsData.HealthLeftLeg.ToString(),
			this.method_2(heathsData.HealthLeftLegBL),
			this.method_3(heathsData.HealthLeftLegBroken),
			" ",
			heathsData.HealthRightLeg.ToString(),
			this.method_2(heathsData.HealthRightLegBL),
			this.method_3(heathsData.HealthRightLegBroken)
		}), Color.white, Color.white, true);
		this.stringBuilder_0.AppendLabeledValue("Energy", heathsData.Energy.ToString("F"), Color.white, Color.white, true);
		this.stringBuilder_0.AppendLabeledValue("Hydration", heathsData.Hydration.ToString("F"), Color.white, Color.white, true);
		this.stringBuilder_0.AppendLine("Effects:", Color.white);
		string[] array = heathsData.Effects.ToString("G").Split(',', StringSplitOptions.None);
		for (int i = 0; i < array.Length; i++)
		{
			if (i == 0)
			{
				this.stringBuilder_0.Append(array[i], Color.yellow);
			}
			else if (i % 2 == 0)
			{
				this.stringBuilder_0.AppendLine(array[i], Color.yellow);
			}
			else
			{
				this.stringBuilder_0.Append(array[i], Color.yellow);
			}
		}
		return this.stringBuilder_0.ToString();
	}

	// Token: 0x040036BB RID: 14011
	public DebugTextPanelWithManualLayout TextPanel;

	// Token: 0x040036BC RID: 14012
	private readonly string string_0 = new Color(0.8f, 0.8f, 0.8f).GetRichTextColor();

	// Token: 0x040036BD RID: 14013
	private readonly string string_1 = new Color(0.25f, 1f, 0.2f).GetRichTextColor();

	// Token: 0x040036BE RID: 14014
	private readonly StringBuilder stringBuilder_0 = new StringBuilder();

	// Token: 0x040036BF RID: 14015
	private RectTransform rectTransform_0;
}
