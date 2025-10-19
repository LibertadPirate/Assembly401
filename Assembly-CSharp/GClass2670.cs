using System;
using Comfort.Common;
using EFT;
using EFT.Animations.NewRecoil;
using UnityEngine;

// Token: 0x020015E7 RID: 5607
public class GClass2670 : GInterface281
{
	// Token: 0x0600B1BA RID: 45498 RVA: 0x001EE0AB File Offset: 0x001EC2AB
	public GClass2670(GClass2669 viewer, Player player)
	{
		this.Gclass2669_0 = viewer;
		this.Player_0 = player;
		this.Player_0.OnHandsControllerChanged += this.method_4;
		this.method_4(null, this.Player_0.HandsController);
	}

	// Token: 0x0600B1BB RID: 45499 RVA: 0x005176F8 File Offset: 0x005158F8
	public void Update()
	{
		GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
		if (this.Bool_5)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label("BAD DATA", this.method_9(), Array.Empty<GUILayoutOption>());
			GUILayout.EndHorizontal();
		}
		if (this.Bool_6)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label("SUCCESS UPDATE DATA", this.method_8(), Array.Empty<GUILayoutOption>());
			GUILayout.EndHorizontal();
		}
		GUILayout.EndVertical();
		GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
		if (this.Bool_2)
		{
			this.method_0();
		}
		if (this.Bool_3)
		{
			if (this.Bool_4)
			{
				this.method_1();
			}
			else
			{
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				GUILayout.Label("NO BIPOD ON GUN - ADD BIPOD FOR BIPOD SETTINGS", this.method_5(), Array.Empty<GUILayoutOption>());
				GUILayout.EndHorizontal();
			}
		}
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		this.Bool_2 = GUILayout.Toggle(this.Bool_2, this.Bool_2 ? "HIDE MOUNTING" : "SHOW MOUNTING", this.method_7(), Array.Empty<GUILayoutOption>());
		this.Bool_3 = GUILayout.Toggle(this.Bool_3, this.Bool_3 ? "HIDE BIPOD" : "SHOW BIPOD", this.method_7(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		this.Bool_0 = GUILayout.Button("Submit", Array.Empty<GUILayoutOption>());
		this.Bool_1 = GUILayout.Button("Back", Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.EndVertical();
		this.method_2();
	}

	// Token: 0x0600B1BC RID: 45500 RVA: 0x00517888 File Offset: 0x00515A88
	public void method_0()
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("MOUNTING SETTINGS", this.method_5(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		if (this.Player_0.ProceduralWeaponAnimation.Shootingg.CurrentRecoilEffect is NewRecoilShotEffect)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label("!!!IMPORTANT - MOUNTING RECOIL RESETS TO BASE ON ENTER AND EXIT MOUNTING!!!", this.method_5(), Array.Empty<GUILayoutOption>());
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label("Horizontal Mounting Recoil Multiplier: ", this.method_7(), Array.Empty<GUILayoutOption>());
			this.String_1 = GUILayout.TextField(this.String_1 ?? "", this.method_6(), Array.Empty<GUILayoutOption>());
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label("Vertical Mounting Recoil Multiplier: ", this.method_7(), Array.Empty<GUILayoutOption>());
			this.String_0 = GUILayout.TextField(this.String_0 ?? "", this.method_6(), Array.Empty<GUILayoutOption>());
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label("Mounting Return Speed Hand Multiplier: ", this.method_7(), Array.Empty<GUILayoutOption>());
			this.String_2 = GUILayout.TextField(this.String_2 ?? "", this.method_6(), Array.Empty<GUILayoutOption>());
			GUILayout.EndHorizontal();
		}
		else
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label("Gun Using old recoil. Mounting Recoil Muiltipliers not available", this.method_7(), Array.Empty<GUILayoutOption>());
			GUILayout.EndHorizontal();
		}
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Mounting Camera Snap Multiplier: ", this.method_7(), Array.Empty<GUILayoutOption>());
		this.String_3 = GUILayout.TextField(this.String_3 ?? "", this.method_6(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Vertical Mounting Stamina Multiplier: ", this.method_7(), Array.Empty<GUILayoutOption>());
		this.String_4 = GUILayout.TextField(this.String_4 ?? "", this.method_6(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Horizontal Mounting Stamina Multiplier: ", this.method_7(), Array.Empty<GUILayoutOption>());
		this.String_5 = GUILayout.TextField(this.String_5 ?? "", this.method_6(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Horizontal Mounting Out Of Breath Shake Multiplier: ", this.method_7(), Array.Empty<GUILayoutOption>());
		this.String_7 = GUILayout.TextField(this.String_7 ?? "", this.method_6(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Vertical Mounting Out Of Breath Shake Multiplier: ", this.method_7(), Array.Empty<GUILayoutOption>());
		this.String_6 = GUILayout.TextField(this.String_6 ?? "", this.method_6(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
	}

	// Token: 0x0600B1BD RID: 45501 RVA: 0x00517B6C File Offset: 0x00515D6C
	public void method_1()
	{
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("BIPOD SETTINGS", this.method_5(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		if (this.Player_0.ProceduralWeaponAnimation.Shootingg.CurrentRecoilEffect is NewRecoilShotEffect)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label("Bipod Recoil Multiplier: ", this.method_7(), Array.Empty<GUILayoutOption>());
			this.String_8 = GUILayout.TextField(this.String_8 ?? "", this.method_6(), Array.Empty<GUILayoutOption>());
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label("Bipod Return Speed Hand Multiplier: ", this.method_7(), Array.Empty<GUILayoutOption>());
			this.String_10 = GUILayout.TextField(this.String_10 ?? "", this.method_6(), Array.Empty<GUILayoutOption>());
			GUILayout.EndHorizontal();
		}
		else
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label("Gun Using old recoil. Bipod Recoil Muiltiplier not available", this.method_7(), Array.Empty<GUILayoutOption>());
			GUILayout.EndHorizontal();
		}
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Bipod Camera Snap Multiplier: ", this.method_7(), Array.Empty<GUILayoutOption>());
		this.String_10 = GUILayout.TextField(this.String_10 ?? "", this.method_6(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Bipod Stamina Multiplier: ", this.method_7(), Array.Empty<GUILayoutOption>());
		this.String_11 = GUILayout.TextField(this.String_11 ?? "", this.method_6(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Bipod Out Of Breath Shake Multiplier: ", this.method_7(), Array.Empty<GUILayoutOption>());
		this.String_12 = GUILayout.TextField(this.String_12 ?? "", this.method_6(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Label("Bipod Motion Multiplier: ", this.method_7(), Array.Empty<GUILayoutOption>());
		this.String_13 = GUILayout.TextField(this.String_13 ?? "", this.method_6(), Array.Empty<GUILayoutOption>());
		GUILayout.EndHorizontal();
	}

	// Token: 0x0600B1BE RID: 45502 RVA: 0x00517D98 File Offset: 0x00515F98
	public void method_2()
	{
		if (this.Bool_0)
		{
			this.method_3();
		}
		if (this.Bool_1)
		{
			this.Player_0.OnHandsControllerChanged -= this.method_4;
			this.Gclass2669_0.SetAsCurrent(this.Gclass2669_0.StartPage);
		}
	}

	// Token: 0x0600B1BF RID: 45503 RVA: 0x00517DE8 File Offset: 0x00515FE8
	public void method_3()
	{
		try
		{
			Singleton<BackendConfigSettingsClass>.Instance.Stamina.MountingVerticalAimDrainRateMultiplier = Convert.ToSingle(this.String_4);
			Singleton<BackendConfigSettingsClass>.Instance.Stamina.MountingHorizontalAimDrainRateMultiplier = Convert.ToSingle(this.String_5);
			Singleton<BackendConfigSettingsClass>.Instance.Stamina.BipodAimDrainRateMultiplier = Convert.ToSingle(this.String_11);
			Singleton<BackendConfigSettingsClass>.Instance.MountingSettings.MovementSettings.MountingSwayFactorModifier = Convert.ToSingle(this.String_13);
			this.Player_0.ProceduralWeaponAnimation.MountingCameraSmoothRecoilMultiplier = Convert.ToSingle(this.String_3);
			this.Player_0.ProceduralWeaponAnimation.BipodCameraSmoothRecoilMultiplier = Convert.ToSingle(this.String_10);
			this.Player_0.ProceduralWeaponAnimation.Breath.MountingVerticalOutOfBreathMultiplier = Convert.ToSingle(this.String_6);
			this.Player_0.ProceduralWeaponAnimation.Breath.MountingHorizontalOutOfBreathMultiplier = Convert.ToSingle(this.String_7);
			this.Player_0.ProceduralWeaponAnimation.Breath.BipodOutOfBreathMultiplier = Convert.ToSingle(this.String_12);
			this.Player_0.ProceduralWeaponAnimation.MotionReact.BipodModifier = Convert.ToSingle(this.String_13);
			NewRecoilShotEffect newRecoilShotEffect = this.Player_0.ProceduralWeaponAnimation.Shootingg.CurrentRecoilEffect as NewRecoilShotEffect;
			if (newRecoilShotEffect != null)
			{
				newRecoilShotEffect.HandRotationRecoil.MountVerticalRecoilMultiplier = Convert.ToSingle(this.String_0);
				newRecoilShotEffect.HandRotationRecoil.MountHorizontalRecoilMultiplier = Convert.ToSingle(this.String_1);
				newRecoilShotEffect.HandRotationRecoil.BipodRecoilMultiplier = Convert.ToSingle(this.String_8);
				newRecoilShotEffect.HandRotationRecoil.MountingReturnHandSpeedMultiplier = Convert.ToSingle(this.String_2);
				newRecoilShotEffect.HandRotationRecoil.BipodReturnHandSpeedMultiplier = Convert.ToSingle(this.String_9);
			}
			Player.FirearmController firearmController = this.Player_0.HandsController as Player.FirearmController;
			if (firearmController != null && firearmController.HasBipod)
			{
				BipodTemplateClass bipodTemplateClass = firearmController.Bipod.Template as BipodTemplateClass;
				if (bipodTemplateClass == null)
				{
					return;
				}
				bipodTemplateClass.BipodRecoilMultiplier = Convert.ToSingle(this.String_8);
				bipodTemplateClass.BipodCameraSnapMultiplier = Convert.ToSingle(this.String_10);
				bipodTemplateClass.BipodReturnHandSpeedMultiplier = Convert.ToSingle(this.String_9);
				bipodTemplateClass.BipodOutOfStaminaBreathMultiplier = Convert.ToSingle(this.String_12);
			}
			this.Bool_5 = false;
			this.Bool_6 = true;
		}
		catch
		{
			this.Bool_5 = true;
			this.Bool_6 = false;
		}
	}

	// Token: 0x0600B1C0 RID: 45504 RVA: 0x00518058 File Offset: 0x00516258
	public void method_4(Player.AbstractHandsController _, Player.AbstractHandsController newHands)
	{
		this.String_4 = Singleton<BackendConfigSettingsClass>.Instance.Stamina.MountingVerticalAimDrainRateMultiplier.ToString();
		this.String_5 = Singleton<BackendConfigSettingsClass>.Instance.Stamina.MountingHorizontalAimDrainRateMultiplier.ToString();
		this.String_11 = Singleton<BackendConfigSettingsClass>.Instance.Stamina.BipodAimDrainRateMultiplier.ToString();
		this.String_3 = this.Player_0.ProceduralWeaponAnimation.MountingCameraSmoothRecoilMultiplier.ToString();
		this.String_6 = this.Player_0.ProceduralWeaponAnimation.Breath.MountingVerticalOutOfBreathMultiplier.ToString();
		this.String_7 = this.Player_0.ProceduralWeaponAnimation.Breath.MountingHorizontalOutOfBreathMultiplier.ToString();
		NewRecoilShotEffect newRecoilShotEffect = this.Player_0.ProceduralWeaponAnimation.Shootingg.CurrentRecoilEffect as NewRecoilShotEffect;
		if (newRecoilShotEffect != null)
		{
			this.String_0 = newRecoilShotEffect.HandRotationRecoil.MountVerticalRecoilMultiplier.ToString();
			this.String_1 = newRecoilShotEffect.HandRotationRecoil.MountHorizontalRecoilMultiplier.ToString();
			this.String_2 = newRecoilShotEffect.HandRotationRecoil.MountingReturnHandSpeedMultiplier.ToString();
		}
		this.String_13 = Singleton<BackendConfigSettingsClass>.Instance.MountingSettings.MovementSettings.MountingSwayFactorModifier.ToString();
		this.Bool_4 = false;
		Player.FirearmController firearmController = this.Player_0.HandsController as Player.FirearmController;
		if (firearmController != null && firearmController.HasBipod)
		{
			this.Bool_4 = true;
			BipodItemClass bipod = firearmController.Bipod;
			this.String_8 = bipod.BipodRecoilMultiplier.ToString();
			this.String_10 = bipod.BipodCameraSnapMultiplier.ToString();
			this.String_9 = bipod.BipodReturnHandSpeedMultiplier.ToString();
			this.String_12 = bipod.BipodOutOfStaminaBreathMultiplier.ToString();
		}
	}

	// Token: 0x0600B1C1 RID: 45505 RVA: 0x00518214 File Offset: 0x00516414
	public GUIStyle method_5()
	{
		GUIStyle guistyle = new GUIStyle(GUI.skin.label);
		guistyle.normal.textColor = Color.blue;
		guistyle.fontSize = 14;
		guistyle.fontStyle = FontStyle.Bold;
		guistyle.alignment = TextAnchor.MiddleCenter;
		guistyle.padding = new RectOffset(5, 5, 5, 5);
		guistyle.margin = new RectOffset(0, 0, 5, 5);
		guistyle.normal.background = Texture2D.whiteTexture;
		guistyle.normal.background.Apply();
		return guistyle;
	}

	// Token: 0x0600B1C2 RID: 45506 RVA: 0x001EE0EA File Offset: 0x001EC2EA
	public GUIStyle method_6()
	{
		return new GUIStyle(GUI.skin.textField)
		{
			fixedWidth = 50f,
			fixedHeight = 15f,
			fontSize = 10
		};
	}

	// Token: 0x0600B1C3 RID: 45507 RVA: 0x00518294 File Offset: 0x00516494
	public GUIStyle method_7()
	{
		return new GUIStyle(GUI.skin.label)
		{
			normal = 
			{
				textColor = Color.white
			},
			fontSize = 10,
			fontStyle = FontStyle.Bold,
			alignment = TextAnchor.UpperLeft,
			padding = new RectOffset(5, 5, 5, 5),
			margin = new RectOffset(0, 0, 5, 5)
		};
	}

	// Token: 0x0600B1C4 RID: 45508 RVA: 0x005182F4 File Offset: 0x005164F4
	public GUIStyle method_8()
	{
		return new GUIStyle(GUI.skin.label)
		{
			fontStyle = FontStyle.Bold,
			alignment = TextAnchor.MiddleCenter,
			normal = 
			{
				textColor = Color.green
			},
			fontSize = 12,
			normal = 
			{
				background = Texture2D.grayTexture
			}
		};
	}

	// Token: 0x0600B1C5 RID: 45509 RVA: 0x00518348 File Offset: 0x00516548
	public GUIStyle method_9()
	{
		return new GUIStyle(GUI.skin.label)
		{
			fontStyle = FontStyle.Bold,
			alignment = TextAnchor.MiddleCenter,
			normal = 
			{
				textColor = Color.red,
				background = Texture2D.grayTexture
			},
			fontSize = 12
		};
	}

	// Token: 0x04008FA9 RID: 36777
	[NonSerialized]
	public GClass2669 Gclass2669_0;

	// Token: 0x04008FAA RID: 36778
	[NonSerialized]
	public Player Player_0;

	// Token: 0x04008FAB RID: 36779
	[NonSerialized]
	public string String_0;

	// Token: 0x04008FAC RID: 36780
	[NonSerialized]
	public string String_1;

	// Token: 0x04008FAD RID: 36781
	[NonSerialized]
	public string String_2;

	// Token: 0x04008FAE RID: 36782
	[NonSerialized]
	public string String_3;

	// Token: 0x04008FAF RID: 36783
	[NonSerialized]
	public string String_4;

	// Token: 0x04008FB0 RID: 36784
	[NonSerialized]
	public string String_5;

	// Token: 0x04008FB1 RID: 36785
	[NonSerialized]
	public string String_6;

	// Token: 0x04008FB2 RID: 36786
	[NonSerialized]
	public string String_7;

	// Token: 0x04008FB3 RID: 36787
	[NonSerialized]
	public string String_8;

	// Token: 0x04008FB4 RID: 36788
	[NonSerialized]
	public string String_9;

	// Token: 0x04008FB5 RID: 36789
	[NonSerialized]
	public string String_10;

	// Token: 0x04008FB6 RID: 36790
	[NonSerialized]
	public string String_11;

	// Token: 0x04008FB7 RID: 36791
	[NonSerialized]
	public string String_12;

	// Token: 0x04008FB8 RID: 36792
	[NonSerialized]
	public string String_13;

	// Token: 0x04008FB9 RID: 36793
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04008FBA RID: 36794
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04008FBB RID: 36795
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x04008FBC RID: 36796
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x04008FBD RID: 36797
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x04008FBE RID: 36798
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x04008FBF RID: 36799
	[NonSerialized]
	public bool Bool_6;
}
