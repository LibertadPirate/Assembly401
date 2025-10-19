using System;
using System.Collections.Generic;
using AnimationEventSystem;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020005FB RID: 1531
public abstract class GClass756
{
	// Token: 0x06003218 RID: 12824 RVA: 0x00338A0C File Offset: 0x00336C0C
	public static void AnimatorEventHandler(List<IActorEvents> eventsConsumers, int functionNameHash, AnimationEventParameter parameter)
	{
		GClass756.Delegate1 @delegate = null;
		if (GClass756.Dictionary_0.TryGetValue(functionNameHash, out @delegate))
		{
			@delegate(eventsConsumers, parameter);
			return;
		}
		string text;
		if (GClass756.Dictionary_1.TryGetValue(functionNameHash, out text))
		{
			Debug.LogErrorFormat("FATAL There is no handler for <b>{0}</b>", new object[]
			{
				text
			});
			return;
		}
		Debug.LogErrorFormat("FATAL There is no handler for hash:<b>{0}</b>", new object[]
		{
			functionNameHash
		});
	}

	// Token: 0x06003219 RID: 12825 RVA: 0x00197D78 File Offset: 0x00195F78
	public static void smethod_0(List<IActorEvents> eventsConsumers, string functionName, AnimationEventParameter parameter)
	{
		GClass756.AnimatorEventHandler(eventsConsumers, functionName.GetHashCode(), parameter);
	}

	// Token: 0x0600321A RID: 12826 RVA: 0x00338A70 File Offset: 0x00336C70
	public static void smethod_1([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnAddAmmoInChamber();
		}
	}

	// Token: 0x0600321B RID: 12827 RVA: 0x00338A9C File Offset: 0x00336C9C
	public static void smethod_2([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnAddAmmoInMag();
		}
	}

	// Token: 0x0600321C RID: 12828 RVA: 0x00338AC8 File Offset: 0x00336CC8
	public static void smethod_3([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnArm();
		}
	}

	// Token: 0x0600321D RID: 12829 RVA: 0x00338AF4 File Offset: 0x00336CF4
	public static void smethod_4([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnCook();
		}
	}

	// Token: 0x0600321E RID: 12830 RVA: 0x00338B20 File Offset: 0x00336D20
	public static void smethod_5([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnDelAmmoChamber();
		}
	}

	// Token: 0x0600321F RID: 12831 RVA: 0x00338B4C File Offset: 0x00336D4C
	public static void smethod_6([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnDelAmmoFromMag();
		}
	}

	// Token: 0x06003220 RID: 12832 RVA: 0x00338B78 File Offset: 0x00336D78
	public static void smethod_7([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnDisarm();
		}
	}

	// Token: 0x06003221 RID: 12833 RVA: 0x00338BA4 File Offset: 0x00336DA4
	public static void smethod_8([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnFireEnd();
		}
	}

	// Token: 0x06003222 RID: 12834 RVA: 0x00338BD0 File Offset: 0x00336DD0
	public static void smethod_9([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnFiringBullet();
		}
	}

	// Token: 0x06003223 RID: 12835 RVA: 0x00338BFC File Offset: 0x00336DFC
	public static void smethod_10([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnFoldOff();
		}
	}

	// Token: 0x06003224 RID: 12836 RVA: 0x00338C28 File Offset: 0x00336E28
	public static void smethod_11([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnFoldOn();
		}
	}

	// Token: 0x06003225 RID: 12837 RVA: 0x00338C54 File Offset: 0x00336E54
	public static void smethod_12([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnIdleStart();
		}
	}

	// Token: 0x06003226 RID: 12838 RVA: 0x00338C80 File Offset: 0x00336E80
	public static void smethod_13([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnLauncherAppeared();
		}
	}

	// Token: 0x06003227 RID: 12839 RVA: 0x00338CAC File Offset: 0x00336EAC
	public static void smethod_14([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnLauncherDisappeared();
		}
	}

	// Token: 0x06003228 RID: 12840 RVA: 0x00338CD8 File Offset: 0x00336ED8
	public static void smethod_15([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnMagHide();
		}
	}

	// Token: 0x06003229 RID: 12841 RVA: 0x00338D04 File Offset: 0x00336F04
	public static void smethod_16([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnMagIn();
		}
	}

	// Token: 0x0600322A RID: 12842 RVA: 0x00338D30 File Offset: 0x00336F30
	public static void smethod_17([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnMagOut();
		}
	}

	// Token: 0x0600322B RID: 12843 RVA: 0x00338D5C File Offset: 0x00336F5C
	public static void smethod_18([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnMagShow();
		}
	}

	// Token: 0x0600322C RID: 12844 RVA: 0x00338D88 File Offset: 0x00336F88
	public static void smethod_19([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnMessageName();
		}
	}

	// Token: 0x0600322D RID: 12845 RVA: 0x00338DB4 File Offset: 0x00336FB4
	public static void smethod_20([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnMalfunctionOff();
		}
	}

	// Token: 0x0600322E RID: 12846 RVA: 0x00338DE0 File Offset: 0x00336FE0
	public static void smethod_21([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnModChanged();
		}
	}

	// Token: 0x0600322F RID: 12847 RVA: 0x00338E0C File Offset: 0x0033700C
	public static void smethod_22([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnOffBoltCatch();
		}
	}

	// Token: 0x06003230 RID: 12848 RVA: 0x00338E38 File Offset: 0x00337038
	public static void smethod_23([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnOnBoltCatch();
		}
	}

	// Token: 0x06003231 RID: 12849 RVA: 0x00338E64 File Offset: 0x00337064
	public static void smethod_24([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnPutMagToRig();
		}
	}

	// Token: 0x06003232 RID: 12850 RVA: 0x00338E90 File Offset: 0x00337090
	public static void smethod_25([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnRemoveShell();
		}
	}

	// Token: 0x06003233 RID: 12851 RVA: 0x00338EBC File Offset: 0x003370BC
	public static void smethod_26([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnReplaceSecondMag();
		}
	}

	// Token: 0x06003234 RID: 12852 RVA: 0x00338EE8 File Offset: 0x003370E8
	public static void smethod_27([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnShellEject();
		}
	}

	// Token: 0x06003235 RID: 12853 RVA: 0x00338F14 File Offset: 0x00337114
	public static void smethod_28([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnShowAmmo(parameter.BoolParam);
		}
	}

	// Token: 0x06003236 RID: 12854 RVA: 0x00338F48 File Offset: 0x00337148
	public static void smethod_29([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnShowMag();
		}
	}

	// Token: 0x06003237 RID: 12855 RVA: 0x00338F74 File Offset: 0x00337174
	public static void smethod_30([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnSliderOut();
		}
	}

	// Token: 0x06003238 RID: 12856 RVA: 0x00338FA0 File Offset: 0x003371A0
	public static void smethod_31([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnSound(parameter.StringParam);
		}
	}

	// Token: 0x06003239 RID: 12857 RVA: 0x00338FD4 File Offset: 0x003371D4
	public static void smethod_32([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnSoundAtPoint(parameter.StringParam);
		}
	}

	// Token: 0x0600323A RID: 12858 RVA: 0x00339008 File Offset: 0x00337208
	public static void smethod_33([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnStartUtilityOperation();
		}
	}

	// Token: 0x0600323B RID: 12859 RVA: 0x00339034 File Offset: 0x00337234
	public static void smethod_34([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnThirdAction(parameter.IntParam);
		}
	}

	// Token: 0x0600323C RID: 12860 RVA: 0x00339068 File Offset: 0x00337268
	public static void smethod_35([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnUseProp(parameter.BoolParam);
		}
	}

	// Token: 0x0600323D RID: 12861 RVA: 0x0033909C File Offset: 0x0033729C
	public static void smethod_36([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnUseSecondMagForReload();
		}
	}

	// Token: 0x0600323E RID: 12862 RVA: 0x003390C8 File Offset: 0x003372C8
	public static void smethod_37([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnWeapIn();
		}
	}

	// Token: 0x0600323F RID: 12863 RVA: 0x003390F4 File Offset: 0x003372F4
	public static void smethod_38([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnWeapOut();
		}
	}

	// Token: 0x06003240 RID: 12864 RVA: 0x00339120 File Offset: 0x00337320
	public static void smethod_39([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnBackpackDrop();
		}
	}

	// Token: 0x06003241 RID: 12865 RVA: 0x0033914C File Offset: 0x0033734C
	public static void smethod_40([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnComboPlanning();
		}
	}

	// Token: 0x06003242 RID: 12866 RVA: 0x00339178 File Offset: 0x00337378
	public static void smethod_41([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnCurrentAnimStateEnded();
		}
	}

	// Token: 0x06003243 RID: 12867 RVA: 0x003391A4 File Offset: 0x003373A4
	public static void smethod_42([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnSetActiveObject(parameter.IntParam);
		}
	}

	// Token: 0x06003244 RID: 12868 RVA: 0x003391D8 File Offset: 0x003373D8
	public static void smethod_43([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OnDeactivateObject(parameter.IntParam);
		}
	}

	// Token: 0x06003245 RID: 12869 RVA: 0x0033920C File Offset: 0x0033740C
	public static void smethod_44([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].ReloadTest();
		}
	}

	// Token: 0x06003246 RID: 12870 RVA: 0x00339238 File Offset: 0x00337438
	public static void smethod_45([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].BipodOpen();
		}
	}

	// Token: 0x06003247 RID: 12871 RVA: 0x00339264 File Offset: 0x00337464
	public static void smethod_46([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].BipodClose();
		}
	}

	// Token: 0x06003248 RID: 12872 RVA: 0x00339290 File Offset: 0x00337490
	public static void smethod_47([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].OutUse();
		}
	}

	// Token: 0x06003249 RID: 12873 RVA: 0x003392BC File Offset: 0x003374BC
	public static void smethod_48([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].AimReady();
		}
	}

	// Token: 0x0600324A RID: 12874 RVA: 0x003392E8 File Offset: 0x003374E8
	public static void smethod_49([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].IdleReady();
		}
	}

	// Token: 0x0600324B RID: 12875 RVA: 0x00339314 File Offset: 0x00337514
	public static void smethod_50([NotNull] List<IActorEvents> eventsConsumers, AnimationEventParameter parameter)
	{
		for (int i = eventsConsumers.Count - 1; i >= 0; i--)
		{
			eventsConsumers[i].DropWeapon();
		}
	}

	// Token: 0x04002769 RID: 10089
	[NonSerialized]
	public static Dictionary<int, GClass756.Delegate1> Dictionary_0 = new Dictionary<int, GClass756.Delegate1>
	{
		{
			-508605542,
			new GClass756.Delegate1(GClass756.smethod_1)
		},
		{
			-1583670125,
			new GClass756.Delegate1(GClass756.smethod_2)
		},
		{
			386854108,
			new GClass756.Delegate1(GClass756.smethod_3)
		},
		{
			963907342,
			new GClass756.Delegate1(GClass756.smethod_4)
		},
		{
			-945517627,
			new GClass756.Delegate1(GClass756.smethod_5)
		},
		{
			1434365820,
			new GClass756.Delegate1(GClass756.smethod_6)
		},
		{
			1239352288,
			new GClass756.Delegate1(GClass756.smethod_7)
		},
		{
			-1677976749,
			new GClass756.Delegate1(GClass756.smethod_8)
		},
		{
			-58181185,
			new GClass756.Delegate1(GClass756.smethod_9)
		},
		{
			-1051941490,
			new GClass756.Delegate1(GClass756.smethod_10)
		},
		{
			1704018560,
			new GClass756.Delegate1(GClass756.smethod_11)
		},
		{
			198060848,
			new GClass756.Delegate1(GClass756.smethod_12)
		},
		{
			1390148366,
			new GClass756.Delegate1(GClass756.smethod_13)
		},
		{
			148436330,
			new GClass756.Delegate1(GClass756.smethod_14)
		},
		{
			798565163,
			new GClass756.Delegate1(GClass756.smethod_15)
		},
		{
			1258896930,
			new GClass756.Delegate1(GClass756.smethod_16)
		},
		{
			1947938901,
			new GClass756.Delegate1(GClass756.smethod_17)
		},
		{
			1551431816,
			new GClass756.Delegate1(GClass756.smethod_18)
		},
		{
			1724675694,
			new GClass756.Delegate1(GClass756.smethod_19)
		},
		{
			1041383721,
			new GClass756.Delegate1(GClass756.smethod_20)
		},
		{
			1199378086,
			new GClass756.Delegate1(GClass756.smethod_21)
		},
		{
			2091345647,
			new GClass756.Delegate1(GClass756.smethod_22)
		},
		{
			-1518700811,
			new GClass756.Delegate1(GClass756.smethod_23)
		},
		{
			2146162989,
			new GClass756.Delegate1(GClass756.smethod_24)
		},
		{
			211630556,
			new GClass756.Delegate1(GClass756.smethod_25)
		},
		{
			443236115,
			new GClass756.Delegate1(GClass756.smethod_26)
		},
		{
			-1819682913,
			new GClass756.Delegate1(GClass756.smethod_27)
		},
		{
			-1662010579,
			new GClass756.Delegate1(GClass756.smethod_28)
		},
		{
			903577754,
			new GClass756.Delegate1(GClass756.smethod_29)
		},
		{
			-1349190221,
			new GClass756.Delegate1(GClass756.smethod_30)
		},
		{
			1554795451,
			new GClass756.Delegate1(GClass756.smethod_31)
		},
		{
			-833254918,
			new GClass756.Delegate1(GClass756.smethod_32)
		},
		{
			1134400241,
			new GClass756.Delegate1(GClass756.smethod_33)
		},
		{
			-612501071,
			new GClass756.Delegate1(GClass756.smethod_34)
		},
		{
			-1376281788,
			new GClass756.Delegate1(GClass756.smethod_35)
		},
		{
			67499002,
			new GClass756.Delegate1(GClass756.smethod_36)
		},
		{
			-224219248,
			new GClass756.Delegate1(GClass756.smethod_37)
		},
		{
			1174204865,
			new GClass756.Delegate1(GClass756.smethod_38)
		},
		{
			224242560,
			new GClass756.Delegate1(GClass756.smethod_39)
		},
		{
			1777082373,
			new GClass756.Delegate1(GClass756.smethod_40)
		},
		{
			1051598138,
			new GClass756.Delegate1(GClass756.smethod_41)
		},
		{
			1350263048,
			new GClass756.Delegate1(GClass756.smethod_42)
		},
		{
			1537525950,
			new GClass756.Delegate1(GClass756.smethod_43)
		},
		{
			-1429466465,
			new GClass756.Delegate1(GClass756.smethod_44)
		},
		{
			1527071002,
			new GClass756.Delegate1(GClass756.smethod_45)
		},
		{
			-378724418,
			new GClass756.Delegate1(GClass756.smethod_46)
		},
		{
			1865652397,
			new GClass756.Delegate1(GClass756.smethod_47)
		},
		{
			-1708037274,
			new GClass756.Delegate1(GClass756.smethod_48)
		},
		{
			540737411,
			new GClass756.Delegate1(GClass756.smethod_49)
		},
		{
			410839395,
			new GClass756.Delegate1(GClass756.smethod_50)
		}
	};

	// Token: 0x0400276A RID: 10090
	[NonSerialized]
	public static Dictionary<int, string> Dictionary_1 = new Dictionary<int, string>
	{
		{
			-508605542,
			"AddAmmoInChamber"
		},
		{
			-1583670125,
			"AddAmmoInMag"
		},
		{
			386854108,
			"Arm"
		},
		{
			963907342,
			"Cook"
		},
		{
			-945517627,
			"DelAmmoChamber"
		},
		{
			1434365820,
			"DelAmmoFromMag"
		},
		{
			1239352288,
			"Disarm"
		},
		{
			-1677976749,
			"FireEnd"
		},
		{
			-58181185,
			"FiringBullet"
		},
		{
			-1051941490,
			"FoldOff"
		},
		{
			1704018560,
			"FoldOn"
		},
		{
			198060848,
			"IdleStart"
		},
		{
			1390148366,
			"LauncherAppeared"
		},
		{
			148436330,
			"LauncherDisappeared"
		},
		{
			798565163,
			"MagHide"
		},
		{
			1258896930,
			"MagIn"
		},
		{
			1947938901,
			"MagOut"
		},
		{
			1551431816,
			"MagShow"
		},
		{
			1724675694,
			"MessageName"
		},
		{
			1041383721,
			"MalfunctionOff"
		},
		{
			1199378086,
			"ModChanged"
		},
		{
			2091345647,
			"OffBoltCatch"
		},
		{
			-1518700811,
			"OnBoltCatch"
		},
		{
			2146162989,
			"PutMagToRig"
		},
		{
			211630556,
			"RemoveShell"
		},
		{
			443236115,
			"ReplaceSecondMag"
		},
		{
			-1819682913,
			"ShellEject"
		},
		{
			-1662010579,
			"ShowAmmo"
		},
		{
			903577754,
			"ShowMag"
		},
		{
			-1349190221,
			"SliderOut"
		},
		{
			1554795451,
			"Sound"
		},
		{
			-833254918,
			"SoundAtPoint"
		},
		{
			1134400241,
			"StartUtilityOperation"
		},
		{
			-612501071,
			"ThirdAction"
		},
		{
			-1376281788,
			"UseProp"
		},
		{
			67499002,
			"UseSecondMagForReload"
		},
		{
			-224219248,
			"WeapIn"
		},
		{
			1174204865,
			"WeapOut"
		},
		{
			1051598138,
			"OnCurrentAnimStateEnded"
		},
		{
			1350263048,
			"OnSetActiveObject"
		},
		{
			1537525950,
			"OnDeactivateObject"
		},
		{
			-1429466465,
			"ReloadTest"
		},
		{
			1527071002,
			"BipodOpen"
		},
		{
			-378724418,
			"BipodClose"
		},
		{
			1865652397,
			"OutUse"
		},
		{
			-1708037274,
			"AimReady"
		},
		{
			540737411,
			"IdleReady"
		},
		{
			410839395,
			"DropWeapon"
		}
	};

	// Token: 0x020023C7 RID: 9159
	// (Invoke) Token: 0x0601123E RID: 70206
	public delegate void Delegate1(List<IActorEvents> eventsConsumers, AnimationEventParameter parameter);
}
