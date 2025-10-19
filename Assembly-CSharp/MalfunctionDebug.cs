using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;

// Token: 0x02000603 RID: 1539
public class MalfunctionDebug : MonoBehaviour
{
	// Token: 0x060033D9 RID: 13273 RVA: 0x0019929F File Offset: 0x0019749F
	public void SetDebugObject(Player toDebug)
	{
		this.player_0 = toDebug;
		this.method_0();
	}

	// Token: 0x060033DA RID: 13274 RVA: 0x0033C474 File Offset: 0x0033A674
	public void method_0()
	{
		if (this.guistyle_0 == null)
		{
			this.guistyle_0 = new GUIStyle
			{
				alignment = TextAnchor.UpperLeft
			};
			this.texture2D_0 = this.method_5(2, 2, new Color(0.2f, 0.2f, 0.3f, 0.9f));
			this.guistyle_0.normal.background = this.texture2D_0;
			this.guistyle_0.normal.textColor = Color.white;
		}
		if (this.guistyle_1 == null)
		{
			this.guistyle_1 = new GUIStyle
			{
				alignment = TextAnchor.UpperLeft
			};
			this.guistyle_1.normal.background = this.texture2D_0;
			this.guistyle_1.normal.textColor = Color.red;
		}
		if (this.guistyle_2 == null)
		{
			this.guistyle_2 = new GUIStyle
			{
				alignment = TextAnchor.UpperLeft
			};
			this.guistyle_2.normal.background = this.texture2D_0;
			this.guistyle_2.normal.textColor = Color.green;
		}
	}

	// Token: 0x060033DB RID: 13275 RVA: 0x001992AE File Offset: 0x001974AE
	public void method_1(int value)
	{
		this.int_0 = value;
	}

	// Token: 0x060033DC RID: 13276 RVA: 0x001992B7 File Offset: 0x001974B7
	public int method_2(int incVal)
	{
		int result = this.int_0;
		this.int_0 += incVal;
		return result;
	}

	// Token: 0x060033DD RID: 13277 RVA: 0x0033C578 File Offset: 0x0033A778
	public void OnGUI()
	{
		if (this.player_0 == null)
		{
			return;
		}
		if (MonoBehaviourSingleton<PreloaderUI>.Instance.Console.IsConsoleVisible)
		{
			return;
		}
		Player.FirearmController firearmController = this.player_0.HandsController as Player.FirearmController;
		if (firearmController == null)
		{
			return;
		}
		bool isTriggerPressed = firearmController.IsTriggerPressed;
		Weapon item = firearmController.Item;
		bool flag = item.IsBoltCatch && WeaponAnimationSpeedControllerClass.GetBoolBoltCatch(firearmController.FirearmsAnimator.Animator);
		float floatAmmoInChamber = WeaponAnimationSpeedControllerClass.GetFloatAmmoInChamber(firearmController.FirearmsAnimator.Animator);
		float floatAmmoInMag = WeaponAnimationSpeedControllerClass.GetFloatAmmoInMag(firearmController.FirearmsAnimator.Animator);
		CylinderMagazineItemClass cylinderMagazineItemClass = item.GetCurrentMagazine() as CylinderMagazineItemClass;
		float aimingSpeed;
		if (cylinderMagazineItemClass != null)
		{
			string text = "empty";
			int num = 0;
			float num2 = item.CylinderHammerClosed ? (item.DoubleActionAccuracyPenalty * (1f - firearmController.BuffInfo.DoubleActionRecoilReduce) * item.StockDoubleActionAccuracyPenaltyMult) : 0f;
			Vector2 recoilRotationStrength = this.player_0.ProceduralWeaponAnimation.Shootingg.CurrentRecoilEffect.RecoilRotationStrength;
			this.method_1(420);
			GUI.Box(new Rect(10f, (float)this.method_2(20), 320f, 20f), "Hammer closed: " + item.CylinderHammerClosed.ToString(CultureInfo.InvariantCulture), this.guistyle_2);
			GUI.Box(new Rect(10f, (float)this.method_2(20), 320f, 20f), "DoubleActionAccuracyPenalty = " + num2.ToString(CultureInfo.InvariantCulture), this.guistyle_2);
			Rect position = new Rect(10f, (float)this.method_2(20), 320f, 20f);
			string str = "RecoilOnXY = ";
			Vector2 vector = recoilRotationStrength;
			GUI.Box(position, str + vector.ToString(), this.guistyle_2);
			Rect position2 = new Rect(10f, (float)this.method_2(20), 320f, 20f);
			string str2 = "Aim speed = ";
			aimingSpeed = this.player_0.ProceduralWeaponAnimation.AimingSpeed;
			GUI.Box(position2, str2 + aimingSpeed.ToString(), this.guistyle_2);
			for (int i = 0; i < cylinderMagazineItemClass.Camoras.Length; i++)
			{
				num++;
				Rect position3 = new Rect(10f, (float)(500 + num * 20), 320f, 20f);
				string text2 = (cylinderMagazineItemClass.Camoras[i].ContainedItem != null) ? cylinderMagazineItemClass.Camoras[i].ContainedItem.Name : text;
				GUI.Box(position3, text2, (cylinderMagazineItemClass.CurrentCamoraIndex == i) ? this.guistyle_2 : this.guistyle_0);
			}
		}
		int shortNameHash = firearmController.FirearmsAnimator.Animator.GetCurrentAnimatorStateInfo(1).shortNameHash;
		string animStateByNameHash = GClass758.GetAnimStateByNameHash(shortNameHash);
		string currentHandsOperationName = (this.player_0.HandsController as Player.ItemHandsController).CurrentHandsOperationName;
		this.method_1(35);
		GUI.Box(new Rect(10f, (float)this.method_2(20), 220f, 20f), item.ShortName.Localized(null), this.guistyle_0);
		GUI.Box(new Rect(10f, (float)this.method_2(20), 220f, 20f), currentHandsOperationName, this.guistyle_0);
		GUI.Box(new Rect(10f, (float)this.method_2(20), 220f, 20f), string.Format("{0} | {1}", animStateByNameHash, shortNameHash), this.guistyle_0);
		if (!item.AllowMalfunction)
		{
			GUI.Box(new Rect(10f, 35f, 220f, 20f), "Ignore malfunctions (taxonomy, IgnoreMalfunctions parameter) ", this.guistyle_0);
			return;
		}
		BackendConfigSettingsClass instance = Singleton<BackendConfigSettingsClass>.Instance;
		float currentOverheat = item.GetCurrentOverheat(GClass1891.PastTime, instance.Overheat, out aimingSpeed);
		AmmoItemClass ammoItemClass = item.Chambers[0].ContainedItem as AmmoItemClass;
		bool flag3;
		bool flag2 = (flag3 = (item.GetCurrentMagazine() != null)) && item.GetCurrentMagazine().Count > 0;
		bool isBoltCatch = item.IsBoltCatch;
		float nextMalfunctionRandom = firearmController.GetNextMalfunctionRandom();
		double durabilityMalfChance;
		float magMalfChance;
		float ammoMalfChance;
		float overheatMalfChance;
		float weaponDurability;
		float totalMalfunctionChance = firearmController.GetTotalMalfunctionChance(ammoItemClass, currentOverheat, out durabilityMalfChance, out magMalfChance, out ammoMalfChance, out overheatMalfChance, out weaponDurability);
		if (!this.dictionary_0.ContainsKey(item))
		{
			this.dictionary_0.Add(item, -1);
		}
		if (!this.dictionary_1.ContainsKey(item))
		{
			this.dictionary_1.Add(item, 0);
		}
		if (Math.Abs(this.float_0 - nextMalfunctionRandom) > Mathf.Epsilon)
		{
			Dictionary<Weapon, int> dictionary = this.dictionary_0;
			Weapon key = item;
			int num3 = dictionary[key];
			dictionary[key] = num3 + 1;
			this.dictionary_1[item] = this.dictionary_0[item];
			if (item.MalfState.State != Weapon.EMalfunctionState.None)
			{
				this.dictionary_0[item] = 0;
			}
		}
		int num4 = (item.MalfState.State == Weapon.EMalfunctionState.None) ? this.dictionary_0[item] : this.dictionary_1[item];
		this.method_1(95);
		GUI.Box(new Rect(10f, (float)this.method_2(20), 220f, 20f), "Shots since malfunction: " + num4.ToString(), this.guistyle_0);
		GUI.Box(new Rect(10f, (float)this.method_2(20), 220f, 20f), "Trigger pressed: " + isTriggerPressed.ToString(), this.guistyle_0);
		GUI.Box(new Rect(10f, (float)this.method_2(20), 220f, 20f), "BoltCatch: " + flag.ToString(), this.guistyle_0);
		GUI.Box(new Rect(10f, (float)this.method_2(20), 220f, 20f), "TotalChance: " + totalMalfunctionChance.ToString(), this.guistyle_0);
		string text3 = (ammoItemClass == null) ? "Empty chamber" : "chamber full";
		if (flag3)
		{
			MagazineItemClass currentMagazine = item.GetCurrentMagazine();
			GUI.Box(new Rect(10f, (float)this.method_2(20), 220f, 20f), string.Format("AmmoInMag: {0}/{1}, {2}", currentMagazine.Count, currentMagazine.MaxCount, text3), this.guistyle_0);
		}
		else
		{
			GUI.Box(new Rect(10f, (float)this.method_2(20), 220f, 20f), text3 ?? "", this.guistyle_0);
		}
		if (flag3)
		{
			GUI.Box(new Rect(10f, (float)this.method_2(20), 220f, 20f), string.Format("ANIM AmmoInMag : {0}, Chamber {1}", floatAmmoInMag, floatAmmoInChamber), this.guistyle_0);
		}
		else
		{
			GUI.Box(new Rect(10f, (float)this.method_2(20), 220f, 20f), string.Format("ANIM Chamber {0}", floatAmmoInChamber), this.guistyle_0);
		}
		if (item.MalfState.State == Weapon.EMalfunctionState.None)
		{
			GUI.Box(new Rect(10f, (float)this.method_2(20), 220f, 20f), "NextAmmoRandom " + nextMalfunctionRandom.ToString(), this.guistyle_0);
		}
		else
		{
			GUI.Box(new Rect(10f, (float)this.method_2(20), 220f, 20f), "CurrentAmmoRandom " + this.float_0.ToString(), this.guistyle_0);
		}
		if (item.MalfState.State != Weapon.EMalfunctionState.None)
		{
			GUI.Box(new Rect(10f, (float)this.method_2(20), 220f, 20f), "Malfunctioned: " + item.MalfState.State.ToString(), this.guistyle_1);
			bool flag4 = item.MalfState.IsKnownMalfunction(this.player_0.Profile.Id);
			bool flag5 = item.MalfState.IsKnownMalfType(this.player_0.Profile.Id);
			GUI.Box(new Rect(10f, (float)this.method_2(20), 220f, 20f), "Is known malfunction: " + flag4.ToString(), this.guistyle_0);
			GUI.Box(new Rect(10f, (float)this.method_2(20), 220f, 20f), "Is known malf type: " + flag5.ToString(), this.guistyle_0);
			float lastMalfunctionTime = item.MalfState.LastMalfunctionTime;
			bool flag6 = item.CanQuickdrawPistolAfterMalf(GClass1891.PastTime, instance.Malfunction);
			GUI.Box(new Rect(10f, (float)this.method_2(20), 220f, 20f), "Last Malf Time: " + lastMalfunctionTime.ToString(), this.guistyle_0);
			GUI.Box(new Rect(10f, (float)this.method_2(20), 220f, 20f), "Can quickdraw pistol: " + flag6.ToString(), flag6 ? this.guistyle_2 : this.guistyle_1);
		}
		else if (item.MalfState.SlideOnOverheatReached && currentOverheat >= instance.Overheat.FixSlideOverheat)
		{
			GUI.Box(new Rect(10f, (float)this.method_2(20), 220f, 20f), "Next shot is Overheat slide!", this.guistyle_1);
		}
		else if (nextMalfunctionRandom <= totalMalfunctionChance)
		{
			GUI.Box(new Rect(10f, (float)this.method_2(20), 220f, 20f), "Next shot malfunctioned!", this.guistyle_1);
		}
		this.list_0.Clear();
		firearmController.GetMalfunctionSources(this.list_0, durabilityMalfChance, magMalfChance, ammoMalfChance, overheatMalfChance, flag2, flag3);
		if (nextMalfunctionRandom <= totalMalfunctionChance && item.MalfState.State == Weapon.EMalfunctionState.None)
		{
			Weapon.EMalfunctionSource emalfunctionSource = GClass820<Weapon.EMalfunctionSource>.GenerateDrop(this.list_0, nextMalfunctionRandom);
			this.method_1(35);
			GUI.Box(new Rect(230f, (float)this.method_2(20), 220f, 120f), "Active source: " + emalfunctionSource.ToString(), this.guistyle_2);
			GUI.Box(new Rect(230f, (float)this.method_2(20), 220f, 120f), this.method_3(this.list_0), this.guistyle_0);
			bool shouldCheckJam = flag2 || !isBoltCatch || !flag3;
			List<GClass820<Weapon.EMalfunctionState>.GStruct49<float, Weapon.EMalfunctionState>> list = new List<GClass820<Weapon.EMalfunctionState>.GStruct49<float, Weapon.EMalfunctionState>>();
			firearmController.GetSpecificMalfunctionVariants(list, ammoItemClass, emalfunctionSource, weaponDurability, flag2, flag3, shouldCheckJam);
			GUI.Box(new Rect(230f, 175f, 220f, 120f), this.method_4(emalfunctionSource, list), this.guistyle_0);
			GUI.Box(new Rect(230f, 55f, 220f, 120f), this.method_3(this.list_0), this.guistyle_0);
		}
		else if (item.MalfState.State != Weapon.EMalfunctionState.None)
		{
			GUI.Box(new Rect(230f, 35f, 220f, 120f), "Active source: " + item.MalfState.Source.ToString(), this.guistyle_2);
		}
		else
		{
			GUI.Box(new Rect(230f, 35f, 220f, 120f), this.method_3(this.list_0), this.guistyle_0);
		}
		this.float_0 = nextMalfunctionRandom;
	}

	// Token: 0x060033DE RID: 13278 RVA: 0x0033D104 File Offset: 0x0033B304
	public string method_3(List<GClass820<Weapon.EMalfunctionSource>.GStruct49<float, Weapon.EMalfunctionSource>> sources)
	{
		string text = "Malfunction sources:";
		foreach (GClass820<Weapon.EMalfunctionSource>.GStruct49<float, Weapon.EMalfunctionSource> gstruct in sources)
		{
			string[] array = new string[5];
			array[0] = text;
			array[1] = "\n";
			array[2] = gstruct.Item2.ToString();
			array[3] = " ";
			int num = 4;
			float item = gstruct.Item1;
			array[num] = item.ToString();
			text = string.Concat(array);
		}
		return text;
	}

	// Token: 0x060033DF RID: 13279 RVA: 0x0033D19C File Offset: 0x0033B39C
	public string method_4(Weapon.EMalfunctionSource currentSource, List<GClass820<Weapon.EMalfunctionState>.GStruct49<float, Weapon.EMalfunctionState>> states)
	{
		string text = "Source variants: " + currentSource.ToString();
		foreach (GClass820<Weapon.EMalfunctionState>.GStruct49<float, Weapon.EMalfunctionState> gstruct in states)
		{
			string[] array = new string[5];
			array[0] = text;
			array[1] = "\n";
			array[2] = gstruct.Item2.ToString();
			array[3] = " ";
			int num = 4;
			float item = gstruct.Item1;
			array[num] = item.ToString();
			text = string.Concat(array);
		}
		return text;
	}

	// Token: 0x060033E0 RID: 13280 RVA: 0x0033D244 File Offset: 0x0033B444
	public Texture2D method_5(int width, int height, Color col)
	{
		Color[] array = new Color[width * height];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = col;
		}
		Texture2D texture2D = new Texture2D(width, height);
		texture2D.SetPixels(array);
		texture2D.Apply();
		return texture2D;
	}

	// Token: 0x060033E1 RID: 13281 RVA: 0x001992CD File Offset: 0x001974CD
	public void OnDestroy()
	{
		UnityEngine.Object.DestroyImmediate(this.texture2D_0);
	}

	// Token: 0x060033E2 RID: 13282 RVA: 0x0033D284 File Offset: 0x0033B484
	public static void SimulateShotsAndGatherStats(int shotsCount, Player.FirearmController firearmController, string filePath = null)
	{
		float ammoMalfChanceMult = Singleton<BackendConfigSettingsClass>.Instance.Malfunction.AmmoMalfChanceMult;
		float magazineMalfChanceMult = Singleton<BackendConfigSettingsClass>.Instance.Malfunction.MagazineMalfChanceMult;
		Weapon item = firearmController.Item;
		AmmoItemClass ammoToFire = item.Chambers[0].ContainedItem as AmmoItemClass;
		bool isMagazineInserted;
		bool hasAmmoInMag = (isMagazineInserted = (item.GetCurrentMagazine() != null)) && item.GetCurrentMagazine().Count > 0;
		bool isBoltCatch = item.IsBoltCatch;
		int num = 0;
		int num2 = 0;
		List<int> list = new List<int>();
		Dictionary<Weapon.EMalfunctionState, int> dictionary = new Dictionary<Weapon.EMalfunctionState, int>();
		float num3 = Mathf.Floor(item.Repairable.Durability / item.Repairable.MaxDurability * 100f);
		BackendConfigSettingsClass instance = Singleton<BackendConfigSettingsClass>.Instance;
		float num4;
		float currentOverheat = item.GetCurrentOverheat(GClass1891.PastTime, instance.Overheat, out num4);
		for (int i = 0; i < shotsCount; i++)
		{
			Weapon.EMalfunctionSource emalfunctionSource;
			Weapon.EMalfunctionState malfunctionState = firearmController.GetMalfunctionState(ammoToFire, hasAmmoInMag, isBoltCatch, isMagazineInserted, currentOverheat, instance.Overheat.FixSlideOverheat, out emalfunctionSource);
			if (malfunctionState == Weapon.EMalfunctionState.None)
			{
				num2++;
			}
			else
			{
				if (dictionary.ContainsKey(malfunctionState))
				{
					Dictionary<Weapon.EMalfunctionState, int> dictionary2 = dictionary;
					Weapon.EMalfunctionState key = malfunctionState;
					int num5 = dictionary2[key];
					dictionary2[key] = num5 + 1;
				}
				else
				{
					dictionary.Add(malfunctionState, 1);
				}
				list.Add(num2);
				num2 = 0;
				num++;
			}
		}
		int num6 = 0;
		int b = int.MinValue;
		int b2 = int.MaxValue;
		double durabilityMalfChance;
		float num7;
		float num8;
		float overheatMalfChance;
		float totalMalfunctionChance = firearmController.GetTotalMalfunctionChance(ammoToFire, currentOverheat, out durabilityMalfChance, out num7, out num8, out overheatMalfChance, out num3);
		num7 /= magazineMalfChanceMult;
		num8 /= ammoMalfChanceMult;
		List<GClass820<Weapon.EMalfunctionSource>.GStruct49<float, Weapon.EMalfunctionSource>> list2 = new List<GClass820<Weapon.EMalfunctionSource>.GStruct49<float, Weapon.EMalfunctionSource>>();
		firearmController.GetMalfunctionSources(list2, durabilityMalfChance, num7, num8, overheatMalfChance, hasAmmoInMag, isMagazineInserted);
		foreach (int num9 in list)
		{
			num6 += num9;
			b = Mathf.Max(num9, b);
			b2 = Mathf.Min(num9, b2);
		}
		num6 = ((list.Count == 0) ? 0 : (num6 / list.Count));
		Debug.Log(string.Concat(new string[]
		{
			"test for ",
			shotsCount.ToString(),
			" shots for weapon ",
			item.Name.Localized(null),
			" results:"
		}));
		Debug.Log("taxonomy base chance " + item.BaseMalfunctionChance.ToString());
		Debug.Log("taxonomy magazine chance " + num7.ToString());
		Debug.Log("taxonomy global mag mod " + magazineMalfChanceMult.ToString());
		Debug.Log("taxonomy ammo chance " + num8.ToString());
		Debug.Log("taxonomy global ammo mod " + ammoMalfChanceMult.ToString());
		Debug.Log("weapon durability " + num3.ToString());
		Debug.Log("overheat malf chance " + overheatMalfChance.ToString());
		Debug.Log("total malfunction chance " + totalMalfunctionChance.ToString());
		foreach (GClass820<Weapon.EMalfunctionSource>.GStruct49<float, Weapon.EMalfunctionSource> gstruct in list2)
		{
			string str = gstruct.Item2.ToString().ToLower();
			string str2 = " chance ";
			float item2 = gstruct.Item1;
			Debug.Log(str + str2 + item2.ToString());
		}
		Debug.Log("malfunctions count: " + num.ToString());
		Debug.Log("max shots count: " + b.ToString());
		Debug.Log("min shots count: " + b2.ToString());
		Debug.Log("avg shots count: " + num6.ToString());
		foreach (KeyValuePair<Weapon.EMalfunctionState, int> keyValuePair in dictionary)
		{
			Debug.Log(keyValuePair.Key.ToString().ToLower() + " occured " + keyValuePair.Value.ToString() + " times.");
		}
		if (!string.IsNullOrEmpty(filePath))
		{
			string text = string.Concat(new string[]
			{
				"test for ",
				shotsCount.ToString(),
				" shots for weapon ",
				item.Name.Localized(null),
				" results:"
			});
			text = text + "\ntaxonomy base chance " + item.BaseMalfunctionChance.ToString();
			text = text + "\ntaxonomy magazine chance " + num7.ToString();
			text = text + "\ntaxonomy global mag mod " + magazineMalfChanceMult.ToString();
			text = text + "\ntaxonomy ammo chance " + num8.ToString();
			text = text + "\ntaxonomy global ammo mod " + ammoMalfChanceMult.ToString();
			text = text + "\nweapon durability " + num3.ToString();
			Debug.Log("overheat malf chance " + overheatMalfChance.ToString());
			text = text + "\ntotal malfunction chance " + totalMalfunctionChance.ToString();
			foreach (GClass820<Weapon.EMalfunctionSource>.GStruct49<float, Weapon.EMalfunctionSource> gstruct2 in list2)
			{
				string[] array = new string[5];
				array[0] = text;
				array[1] = "\n";
				array[2] = gstruct2.Item2.ToString().ToLower();
				array[3] = " chance ";
				int num10 = 4;
				float item2 = gstruct2.Item1;
				array[num10] = item2.ToString();
				text = string.Concat(array);
			}
			text = text + "\nmalfunctions count: " + num.ToString();
			text = text + "\nmax shots count: " + b.ToString();
			text = text + "\nmin shots count: " + b2.ToString();
			text = text + "\navg shots count: " + num6.ToString();
			foreach (KeyValuePair<Weapon.EMalfunctionState, int> keyValuePair2 in dictionary)
			{
				text = string.Concat(new string[]
				{
					text,
					"\n",
					keyValuePair2.Key.ToString().ToLower(),
					" occured ",
					keyValuePair2.Value.ToString(),
					" times."
				});
			}
			text += "\nshot counts between malfunction sequences:";
			foreach (int num11 in list)
			{
				text = text + "\n" + num11.ToString();
			}
			File.WriteAllText(filePath, text);
		}
	}

	// Token: 0x04002813 RID: 10259
	private GUIStyle guistyle_0;

	// Token: 0x04002814 RID: 10260
	private GUIStyle guistyle_1;

	// Token: 0x04002815 RID: 10261
	private GUIStyle guistyle_2;

	// Token: 0x04002816 RID: 10262
	private Texture2D texture2D_0;

	// Token: 0x04002817 RID: 10263
	private Player player_0;

	// Token: 0x04002818 RID: 10264
	private float float_0 = -1f;

	// Token: 0x04002819 RID: 10265
	private int int_0;

	// Token: 0x0400281A RID: 10266
	private List<GClass820<Weapon.EMalfunctionSource>.GStruct49<float, Weapon.EMalfunctionSource>> list_0 = new List<GClass820<Weapon.EMalfunctionSource>.GStruct49<float, Weapon.EMalfunctionSource>>(5);

	// Token: 0x0400281B RID: 10267
	private Dictionary<Weapon, int> dictionary_0 = new Dictionary<Weapon, int>();

	// Token: 0x0400281C RID: 10268
	private Dictionary<Weapon, int> dictionary_1 = new Dictionary<Weapon, int>();
}
