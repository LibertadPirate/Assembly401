using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020007F8 RID: 2040
public class BotInfoIconsPanel : MonoBehaviour
{
	// Token: 0x17000A60 RID: 2656
	// (get) Token: 0x06004312 RID: 17170 RVA: 0x003781D4 File Offset: 0x003763D4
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

	// Token: 0x06004313 RID: 17171 RVA: 0x001A455B File Offset: 0x001A275B
	public void SetBackgroundColor(Color color)
	{
		this.IconsBackImageUpper.color = color;
		this.IconsBackImageLower.color = color;
	}

	// Token: 0x06004314 RID: 17172 RVA: 0x00378200 File Offset: 0x00376400
	public void UpdateIcons(ActorDataStruct actorDataStruct, EEnemyPartVisibleType panelsPlayerVisibleType)
	{
		BotDataStruct botData = actorDataStruct.BotData;
		this.AmmoRemainField.text = botData.Ammo.ToString();
		this.AmmoRemainField.color = (botData.Shooting ? Color.red : Color.white);
		this.CoverObj.SetBool(botData.InCover);
		this.HaveTargetCover.SetBool(botData.CoverIndex > 0);
		this.UnderFire.SetBool(botData.UnderFire);
		this.ParametersChange.SetBool(botData.IsParametesChanged);
		this.EnemyVisibleObj.SetInt((int)panelsPlayerVisibleType);
		this.LookThoughtGrass.SetBool(botData.CanLookThoughtGrass);
		this.CanShoot.SetBool(botData.CanShoot);
		this.InBuildingTarget.SetBool(botData.InBuildingTarget);
		this.InBuildingMe.SetBool(botData.InBuildingMe);
		if (botData.HaveSurgical)
		{
			this.SurgicalObj.SetBool(botData.UseSurgical);
		}
		else
		{
			this.SurgicalObj.SetColor(this.color_0);
		}
		if (botData.HaveMeds)
		{
			this.HealObj.SetBool(botData.UseMeds);
		}
		else
		{
			this.HealObj.SetColor(this.color_0);
		}
		if (botData.Damaged)
		{
			this.DamagedObj.SetBool(botData.UseMeds);
		}
		else
		{
			this.DamagedObj.SetColor(this.color_0);
		}
		if (botData.HaveStimulator)
		{
			this.StimulatorObj.SetBool(botData.UseStimulator);
		}
		else
		{
			this.StimulatorObj.SetColor(this.color_0);
		}
		this.GrenadeObj.SetBool(botData.HaveGrenade);
		if (this.BotMoverCurrentStateIcon != null)
		{
			this.BotMoverCurrentStateIcon.SetBool(botData.BotMoverCurrentState == 2);
		}
		this.UnderbarrelLauncherActivityIcon.gameObject.SetActive(botData.HaveUnderbarrelLauncher);
		if (botData.HaveUnderbarrelLauncher)
		{
			this.UnderbarrelLauncherActivityIcon.SetBool(botData.UnderbarrelLauncherActive);
			this.UnderbarrelLauncherAmmoIcon.SetBool(botData.UnderbarrelLauncherHasAmmoInChamber);
		}
	}

	// Token: 0x040036C6 RID: 14022
	public BotInfoIcon GrenadeObj;

	// Token: 0x040036C7 RID: 14023
	public BotInfoIcon HaveTargetCover;

	// Token: 0x040036C8 RID: 14024
	public BotInfoIcon CoverObj;

	// Token: 0x040036C9 RID: 14025
	public BotInfoIcon EnemyVisibleObj;

	// Token: 0x040036CA RID: 14026
	public BotInfoIcon LookThoughtGrass;

	// Token: 0x040036CB RID: 14027
	public BotInfoIcon CanShoot;

	// Token: 0x040036CC RID: 14028
	public BotInfoIcon InBuildingTarget;

	// Token: 0x040036CD RID: 14029
	public BotInfoIcon InBuildingMe;

	// Token: 0x040036CE RID: 14030
	public BotInfoIcon UnderFire;

	// Token: 0x040036CF RID: 14031
	public BotInfoIcon HealObj;

	// Token: 0x040036D0 RID: 14032
	public BotInfoIcon DamagedObj;

	// Token: 0x040036D1 RID: 14033
	public BotInfoIcon SurgicalObj;

	// Token: 0x040036D2 RID: 14034
	public BotInfoIcon StimulatorObj;

	// Token: 0x040036D3 RID: 14035
	public BotInfoIcon BotMoverCurrentStateIcon;

	// Token: 0x040036D4 RID: 14036
	public BotInfoIcon ParametersChange;

	// Token: 0x040036D5 RID: 14037
	public TextMeshProUGUI AmmoRemainField;

	// Token: 0x040036D6 RID: 14038
	public Image IconsBackImageUpper;

	// Token: 0x040036D7 RID: 14039
	public Image IconsBackImageLower;

	// Token: 0x040036D8 RID: 14040
	public BotInfoIcon UnderbarrelLauncherActivityIcon;

	// Token: 0x040036D9 RID: 14041
	public BotInfoIcon UnderbarrelLauncherAmmoIcon;

	// Token: 0x040036DA RID: 14042
	private Color color_0 = new Color(0.5f, 0.5f, 0.5f, 0.15f);

	// Token: 0x040036DB RID: 14043
	private RectTransform rectTransform_0;
}
