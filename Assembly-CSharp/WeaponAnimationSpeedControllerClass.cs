using System;
using UnityEngine;

// Token: 0x020005FC RID: 1532
public abstract class WeaponAnimationSpeedControllerClass
{
	// Token: 0x0600324C RID: 12876 RVA: 0x00339340 File Offset: 0x00337540
	public static string ParameterHashToName(int hash)
	{
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_ACTIVE)
		{
			return "Active";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_ADDAMMOINCHAMBER)
		{
			return "AddAmmoInChamber";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_ADDAMMOINMAG)
		{
			return "AddAmmoInMag";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_ALTFIRE)
		{
			return "AltFire";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_ARM)
		{
			return "Arm";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_ARMED)
		{
			return "Armed";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_BOLTACTIONRELOAD)
		{
			return "BoltActionReload";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_BOLTCATCH)
		{
			return "BoltCatch";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_CANRELOAD)
		{
			return "CanReload";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_DELAMMOCHAMBER)
		{
			return "DelAmmoChamber";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_DELAMMOFROMMAG)
		{
			return "DelAmmoFromMag";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_DISARM)
		{
			return "Disarm";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_DISCHARGE)
		{
			return "Discharge";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_FASTHIDE)
		{
			return "FastHide";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_FIRE)
		{
			return "Fire";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_GRIP)
		{
			return "Grip";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_HVAT)
		{
			return "Hvat";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_IDLE)
		{
			return "Idle";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_INCOMPATIBLEAMMO)
		{
			return "IncompatibleAmmo";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_INVENTORY)
		{
			return "Inventory";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_ISEXTERNALMAG)
		{
			return "IsExternalMag";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_LAUNCHERREADY)
		{
			return "LauncherReady";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_LOADONE)
		{
			return "LoadOne";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_MAGFULL)
		{
			return "MagFull";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_MAGIN)
		{
			return "MagIn";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_MAGINWEAPON)
		{
			return "MagInWeapon";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_MAGOUT)
		{
			return "MagOut";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_MAGSWAP)
		{
			return "MagSwap";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_MODSET)
		{
			return "ModSet";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_OFFBOLTCATCH)
		{
			return "OffBoltCatch";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_ONBOLTCATCH)
		{
			return "OnBoltCatch";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_PATROL)
		{
			return "Patrol";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_QUICKFIRE)
		{
			return "QuickFire";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_SETFIREMODE0)
		{
			return "SetFiremode0";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_SETFIREMODE1)
		{
			return "SetFiremode1";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_SHELLEJECT)
		{
			return "ShellEject";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_STOCKFOLDED)
		{
			return "StockFolded";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_USELEFTHAND)
		{
			return "UseLeftHand";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_RECHAMBER)
		{
			return "Rechamber";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_MALFUNCTIONREPAIR)
		{
			return "MalfunctionRepair";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_MISFIRESLIDE_UNKNOWN)
		{
			return "MisfireSlideUnknown";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_ROLLCYLINDER)
		{
			return "RollCylinder";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_MASTERINGRELOADABORTED)
		{
			return "MasteringReloadAborted";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_DOUBLEACTION)
		{
			return "DoubleActionFireModeFloat";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_AIM_ANGLE)
		{
			return "Aim_angle";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_AMMOINCHAMBER)
		{
			return "AmmoInChamber";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_AMMOINMAG)
		{
			return "AmmoInMag";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_AMMOCOUNTFORREMOVE)
		{
			return "AmmoCountForRemove";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_CHARACTERID)
		{
			return "CharacterID";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_DEFLECTED)
		{
			return "Deflected";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_EMPTYLINKSCOUNT)
		{
			return "EmptyLinksCount";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_FIREMODE)
		{
			return "FireMode";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_GESTUREINDEX)
		{
			return "GestureIndex";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_GRIPWEIGHT)
		{
			return "GripWeight";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_IDLEPOSITION)
		{
			return "IdlePosition";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_IDLEVAR)
		{
			return "IdleVar";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_LAUNCHERID)
		{
			return "LauncherID";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_LEFTHANDPROGRESS)
		{
			return "LeftHandProgress";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_RADIOCOMMAND)
		{
			return "RadioCommand";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_RELTYPENEW)
		{
			return "RelTypeNew";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_RELTYPEOLD)
		{
			return "RelTypeOld";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_SHELLSINWEAPON)
		{
			return "ShellsInWeapon";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_SHOULDERREACH)
		{
			return "ShoulderReach";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_SPEEDDRAW)
		{
			return "SpeedDraw";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_SPEEDFIX)
		{
			return "SpeedFix";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_SPEEDRELOAD)
		{
			return "SpeedReload";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_STOCKANIMATIONINDEX)
		{
			return "StockAnimationIndex";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_SWINGSPEED)
		{
			return "SwingSpeed";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_THIRDPERSON)
		{
			return "ThirdPerson";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_UNDERMOD)
		{
			return "UnderMod";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_USETIMEMULTIPLIER)
		{
			return "UseTimeMultiplier";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_WEAPONLEVEL)
		{
			return "WeaponLevel";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_CAMORAINDEX)
		{
			return "CamoraIndex";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_CAMORAINDEXFORLOADAMMO)
		{
			return "CamoraIndexForLoadAmmo";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_CAMORAINDEXWITHSHELLFORREMOVE)
		{
			return "CamoraIndexWithShellForRemove";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_CAMORAINDEXFORUNLOADAMMO)
		{
			return "CamoraIndexForRemoveAmmo";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_CAMORAFIREINDEX)
		{
			return "CamoraFireIndex";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_CHAMBERINDEX)
		{
			return "ChamberIndex";
		}
		if (hash == WeaponAnimationSpeedControllerClass.FLOAT_CHAMBERINDEX_WITH_SHELL)
		{
			return "ChamberIndexWithShell";
		}
		if (hash == WeaponAnimationSpeedControllerClass.INT_ANIMATIONVARIANT)
		{
			return "AnimationVariant";
		}
		if (hash == WeaponAnimationSpeedControllerClass.INT_FIREVAR)
		{
			return "FireVar";
		}
		if (hash == WeaponAnimationSpeedControllerClass.INT_GRENADEALTFIRE)
		{
			return "GrenadeAltFire";
		}
		if (hash == WeaponAnimationSpeedControllerClass.INT_GRENADEFIRE)
		{
			return "GrenadeFire";
		}
		if (hash == WeaponAnimationSpeedControllerClass.INT_LACTIONINDEX)
		{
			return "LActionIndex";
		}
		if (hash == WeaponAnimationSpeedControllerClass.INT_PLAYERSTATE)
		{
			return "PlayerState";
		}
		if (hash == WeaponAnimationSpeedControllerClass.INT_THIRDACTION)
		{
			return "ThirdAction";
		}
		if (hash == WeaponAnimationSpeedControllerClass.INT_MALFUNCTION)
		{
			return "Malfunction";
		}
		if (hash == WeaponAnimationSpeedControllerClass.INT_MALFTYPE)
		{
			return "MalfType";
		}
		if (hash == WeaponAnimationSpeedControllerClass.TRIGGER_BUTTERFINGERS)
		{
			return "Butterfingers";
		}
		if (hash == WeaponAnimationSpeedControllerClass.TRIGGER_CHECKAMMO)
		{
			return "CheckAmmo";
		}
		if (hash == WeaponAnimationSpeedControllerClass.TRIGGER_CHECKCHAMBER)
		{
			return "CheckChamber";
		}
		if (hash == WeaponAnimationSpeedControllerClass.TRIGGER_FIREMODECHECK)
		{
			return "FiremodeCheck";
		}
		if (hash == WeaponAnimationSpeedControllerClass.TRIGGER_FIREMODESWITCH)
		{
			return "FiremodeSwitch";
		}
		if (hash == WeaponAnimationSpeedControllerClass.TRIGGER_HAMMERARMED)
		{
			return "HammerArmed";
		}
		if (hash == WeaponAnimationSpeedControllerClass.TRIGGER_FIRINGBULLET)
		{
			return "FiringBullet";
		}
		if (hash == WeaponAnimationSpeedControllerClass.TRIGGER_GESTURE)
		{
			return "Gesture";
		}
		if (hash == WeaponAnimationSpeedControllerClass.TRIGGER_GOMELE)
		{
			return "GoMele";
		}
		if (hash == WeaponAnimationSpeedControllerClass.TRIGGER_HANDREADY)
		{
			return "HandReady";
		}
		if (hash == WeaponAnimationSpeedControllerClass.TRIGGER_IDLETIME)
		{
			return "IdleTime";
		}
		if (hash == WeaponAnimationSpeedControllerClass.TRIGGER_LOOK)
		{
			return "Look";
		}
		if (hash == WeaponAnimationSpeedControllerClass.TRIGGER_MAGINFROMINV)
		{
			return "MagInFromInv";
		}
		if (hash == WeaponAnimationSpeedControllerClass.TRIGGER_MAGOUTFROMINV)
		{
			return "MagOutFromInv";
		}
		if (hash == WeaponAnimationSpeedControllerClass.TRIGGER_MAGSWAPEND)
		{
			return "MagSwapEnd";
		}
		if (hash == WeaponAnimationSpeedControllerClass.TRIGGER_MODSWITCH)
		{
			return "ModSwitch";
		}
		if (hash == WeaponAnimationSpeedControllerClass.TRIGGER_RADIO)
		{
			return "Radio";
		}
		if (hash == WeaponAnimationSpeedControllerClass.TRIGGER_RELOAD)
		{
			return "Reload";
		}
		if (hash == WeaponAnimationSpeedControllerClass.TRIGGER_RELOADFAST)
		{
			return "ReloadFast";
		}
		if (hash == WeaponAnimationSpeedControllerClass.TRIGGER_STOCKSWITCH)
		{
			return "StockSwitch";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_FIREMODE_SPRINT)
		{
			return "FiremodeSprint";
		}
		if (hash == WeaponAnimationSpeedControllerClass.BOOL_SPRINT)
		{
			return "Sprint";
		}
		return "undefined";
	}

	// Token: 0x0600324D RID: 12877 RVA: 0x00197D87 File Offset: 0x00195F87
	public static void SetActive(IAnimator animator, bool active)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_ACTIVE, active);
	}

	// Token: 0x0600324E RID: 12878 RVA: 0x00197D95 File Offset: 0x00195F95
	public static void SetAddAmmoInChamber(IAnimator animator, bool addAmmoInChamber)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_ADDAMMOINCHAMBER, addAmmoInChamber);
	}

	// Token: 0x0600324F RID: 12879 RVA: 0x00197DA3 File Offset: 0x00195FA3
	public static void SetAddAmmoInMag(IAnimator animator, bool addAmmoInMag)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_ADDAMMOINMAG, addAmmoInMag);
	}

	// Token: 0x06003250 RID: 12880 RVA: 0x00197DB1 File Offset: 0x00195FB1
	public static void SetAltFire(IAnimator animator, bool altFire)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_ALTFIRE, altFire);
	}

	// Token: 0x06003251 RID: 12881 RVA: 0x00197DBF File Offset: 0x00195FBF
	public static void SetArm(IAnimator animator, bool arm)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_ARM, arm);
	}

	// Token: 0x06003252 RID: 12882 RVA: 0x00197DCD File Offset: 0x00195FCD
	public static void SetArmed(IAnimator animator, bool armed)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_ARMED, armed);
	}

	// Token: 0x06003253 RID: 12883 RVA: 0x00197DDB File Offset: 0x00195FDB
	public static void SetBoltActionReload(IAnimator animator, bool boltActionReload)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_BOLTACTIONRELOAD, boltActionReload);
	}

	// Token: 0x06003254 RID: 12884 RVA: 0x00197DE9 File Offset: 0x00195FE9
	public static void SetBoltCatch(IAnimator animator, bool boltCatch)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_BOLTCATCH, boltCatch);
	}

	// Token: 0x06003255 RID: 12885 RVA: 0x00197DF7 File Offset: 0x00195FF7
	public static void SetCanReload(IAnimator animator, bool canReload)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_CANRELOAD, canReload);
	}

	// Token: 0x06003256 RID: 12886 RVA: 0x00197E05 File Offset: 0x00196005
	public static void SetDelAmmoChamber(IAnimator animator, bool delAmmoChamber)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_DELAMMOCHAMBER, delAmmoChamber);
	}

	// Token: 0x06003257 RID: 12887 RVA: 0x00197E13 File Offset: 0x00196013
	public static void SetDelAmmoFromMag(IAnimator animator, bool delAmmoFromMag)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_DELAMMOFROMMAG, delAmmoFromMag);
	}

	// Token: 0x06003258 RID: 12888 RVA: 0x00197E21 File Offset: 0x00196021
	public static void SetDisarm(IAnimator animator, bool disarm)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_DISARM, disarm);
	}

	// Token: 0x06003259 RID: 12889 RVA: 0x00197E2F File Offset: 0x0019602F
	public static void SetDischarge(IAnimator animator, bool discharge)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_DISCHARGE, discharge);
	}

	// Token: 0x0600325A RID: 12890 RVA: 0x00197E3D File Offset: 0x0019603D
	public static void SetFastHide(IAnimator animator, bool fastHide)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_FASTHIDE, fastHide);
	}

	// Token: 0x0600325B RID: 12891 RVA: 0x00197E4B File Offset: 0x0019604B
	public static void SetFire(IAnimator animator, bool fire)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_FIRE, fire);
	}

	// Token: 0x0600325C RID: 12892 RVA: 0x00197E59 File Offset: 0x00196059
	public static void SetSprint(IAnimator animator, bool value)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_SPRINT, value);
	}

	// Token: 0x0600325D RID: 12893 RVA: 0x00197E67 File Offset: 0x00196067
	public static void SetGrip(IAnimator animator, bool grip)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_GRIP, grip);
	}

	// Token: 0x0600325E RID: 12894 RVA: 0x00197E75 File Offset: 0x00196075
	public static void SetHvat(IAnimator animator, bool hvat)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_HVAT, hvat);
	}

	// Token: 0x0600325F RID: 12895 RVA: 0x00197E83 File Offset: 0x00196083
	public static void SetIdle(IAnimator animator, bool idle)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_IDLE, idle);
	}

	// Token: 0x06003260 RID: 12896 RVA: 0x00197E91 File Offset: 0x00196091
	public static void SetIncompatibleAmmo(IAnimator animator, bool incompatibleAmmo)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_INCOMPATIBLEAMMO, incompatibleAmmo);
	}

	// Token: 0x06003261 RID: 12897 RVA: 0x00197E9F File Offset: 0x0019609F
	public static void SetInventory(IAnimator animator, bool inventory)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_INVENTORY, inventory);
	}

	// Token: 0x06003262 RID: 12898 RVA: 0x00197EAD File Offset: 0x001960AD
	public static void SetIsExternalMag(IAnimator animator, bool isExternalMag)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_ISEXTERNALMAG, isExternalMag);
	}

	// Token: 0x06003263 RID: 12899 RVA: 0x00197EBB File Offset: 0x001960BB
	public static void SetLauncherReady(IAnimator animator, bool launcherReady)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_LAUNCHERREADY, launcherReady);
	}

	// Token: 0x06003264 RID: 12900 RVA: 0x00197EC9 File Offset: 0x001960C9
	public static void SetLoadOne(IAnimator animator, bool loadOne)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_LOADONE, loadOne);
	}

	// Token: 0x06003265 RID: 12901 RVA: 0x00197ED7 File Offset: 0x001960D7
	public static void SetMagFull(IAnimator animator, bool magFull)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_MAGFULL, magFull);
	}

	// Token: 0x06003266 RID: 12902 RVA: 0x00197EE5 File Offset: 0x001960E5
	public static void SetMagIn(IAnimator animator, bool magIn)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_MAGIN, magIn);
	}

	// Token: 0x06003267 RID: 12903 RVA: 0x00197EF3 File Offset: 0x001960F3
	public static void SetMagInWeapon(IAnimator animator, bool magInWeapon)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_MAGINWEAPON, magInWeapon);
	}

	// Token: 0x06003268 RID: 12904 RVA: 0x00339958 File Offset: 0x00337B58
	public static void SetMagInWeaponFloat(IAnimator animator, bool magInWeapon)
	{
		float value = magInWeapon ? 1f : 0f;
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_MAGINWEAPONFLOAT, value);
	}

	// Token: 0x06003269 RID: 12905 RVA: 0x00197F01 File Offset: 0x00196101
	public static void SetMagOut(IAnimator animator, bool magOut)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_MAGOUT, magOut);
	}

	// Token: 0x0600326A RID: 12906 RVA: 0x00197F0F File Offset: 0x0019610F
	public static void SetMagSwap(IAnimator animator, bool magSwap)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_MAGSWAP, magSwap);
	}

	// Token: 0x0600326B RID: 12907 RVA: 0x00197F1D File Offset: 0x0019611D
	public static void SetMalfunction(IAnimator animator, int val)
	{
		animator.SetInteger(WeaponAnimationSpeedControllerClass.INT_MALFUNCTION, val);
	}

	// Token: 0x0600326C RID: 12908 RVA: 0x00197F2B File Offset: 0x0019612B
	public static void SetMalfunctionType(IAnimator animator, int val)
	{
		animator.SetInteger(WeaponAnimationSpeedControllerClass.INT_MALFTYPE, val);
	}

	// Token: 0x0600326D RID: 12909 RVA: 0x00197F39 File Offset: 0x00196139
	public static void SetChamberIndexForLoadAmmo(IAnimator animator, float val)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_CHAMBERINDEX, val);
	}

	// Token: 0x0600326E RID: 12910 RVA: 0x00197F47 File Offset: 0x00196147
	public static void SetChamberIndexWithShell(IAnimator animator, float val)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_CHAMBERINDEX_WITH_SHELL, val);
	}

	// Token: 0x0600326F RID: 12911 RVA: 0x00197F55 File Offset: 0x00196155
	public static void SetMalfunctionRepair(IAnimator animator, bool val)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_MALFUNCTIONREPAIR, val);
	}

	// Token: 0x06003270 RID: 12912 RVA: 0x00197F63 File Offset: 0x00196163
	public static void SetMisfireSlideUnknown(IAnimator animator, bool val)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_MISFIRESLIDE_UNKNOWN, val);
	}

	// Token: 0x06003271 RID: 12913 RVA: 0x00197F71 File Offset: 0x00196171
	public static void SetRechamber(IAnimator animator, bool val)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_RECHAMBER, val);
	}

	// Token: 0x06003272 RID: 12914 RVA: 0x00197F7F File Offset: 0x0019617F
	public static void SetModSet(IAnimator animator, bool modSet)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_MODSET, modSet);
	}

	// Token: 0x06003273 RID: 12915 RVA: 0x00197F8D File Offset: 0x0019618D
	public static void SetOffBoltCatch(IAnimator animator, bool offBoltCatch)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_OFFBOLTCATCH, offBoltCatch);
	}

	// Token: 0x06003274 RID: 12916 RVA: 0x00197F9B File Offset: 0x0019619B
	public static void SetOnBoltCatch(IAnimator animator, bool onBoltCatch)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_ONBOLTCATCH, onBoltCatch);
	}

	// Token: 0x06003275 RID: 12917 RVA: 0x00197FA9 File Offset: 0x001961A9
	public static void SetPatrol(IAnimator animator, bool patrol)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_PATROL, patrol);
	}

	// Token: 0x06003276 RID: 12918 RVA: 0x00197FB7 File Offset: 0x001961B7
	public static void SetQuickFire(IAnimator animator, bool quickFire)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_QUICKFIRE, quickFire);
	}

	// Token: 0x06003277 RID: 12919 RVA: 0x00197FC5 File Offset: 0x001961C5
	public static void SetSetFiremode0(IAnimator animator, bool setFiremode0)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_SETFIREMODE0, setFiremode0);
	}

	// Token: 0x06003278 RID: 12920 RVA: 0x00197FD3 File Offset: 0x001961D3
	public static void SetSetFiremode1(IAnimator animator, bool setFiremode1)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_SETFIREMODE1, setFiremode1);
	}

	// Token: 0x06003279 RID: 12921 RVA: 0x00197FE1 File Offset: 0x001961E1
	public static void SetShellEject(IAnimator animator, bool shellEject)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_SHELLEJECT, shellEject);
	}

	// Token: 0x0600327A RID: 12922 RVA: 0x00197FEF File Offset: 0x001961EF
	public static void SetStockFolded(IAnimator animator, bool stockFolded)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_STOCKFOLDED, stockFolded);
	}

	// Token: 0x0600327B RID: 12923 RVA: 0x00197FFD File Offset: 0x001961FD
	public static void SetUseLeftHand(IAnimator animator, bool useLeftHand)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_USELEFTHAND, useLeftHand);
	}

	// Token: 0x0600327C RID: 12924 RVA: 0x0019800B File Offset: 0x0019620B
	public static void SetRollToZeroCamora(IAnimator animator, bool value)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_ROLLTOZEROCAMORA, value);
	}

	// Token: 0x0600327D RID: 12925 RVA: 0x00198019 File Offset: 0x00196219
	public static void SetRollCylinder(IAnimator animator, bool value)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_ROLLCYLINDER, value);
	}

	// Token: 0x0600327E RID: 12926 RVA: 0x00198027 File Offset: 0x00196227
	public static void SetDoubleAction(IAnimator animator, float value)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_DOUBLEACTION, value);
	}

	// Token: 0x0600327F RID: 12927 RVA: 0x00198035 File Offset: 0x00196235
	public static void SetAim_angle(IAnimator animator, float aim_angle)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_AIM_ANGLE, aim_angle);
	}

	// Token: 0x06003280 RID: 12928 RVA: 0x00198043 File Offset: 0x00196243
	public static void SetAimingFloat(IAnimator animator, float aimingFloat)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_IS_AIMING, aimingFloat);
	}

	// Token: 0x06003281 RID: 12929 RVA: 0x00198051 File Offset: 0x00196251
	public static void SetPrevAimingFloat(IAnimator animator, float prevAimingFloat)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_PREV_AIMING_STATE, prevAimingFloat);
	}

	// Token: 0x06003282 RID: 12930 RVA: 0x0019805F File Offset: 0x0019625F
	public static void SetAimingInTrigger(IAnimator animator)
	{
		animator.SetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_AIMING_IN);
	}

	// Token: 0x06003283 RID: 12931 RVA: 0x0019806C File Offset: 0x0019626C
	public static void ResetAimingInTrigger(IAnimator animator)
	{
		animator.ResetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_AIMING_IN);
	}

	// Token: 0x06003284 RID: 12932 RVA: 0x00198079 File Offset: 0x00196279
	public static void SetAimingOutTrigger(IAnimator animator)
	{
		animator.SetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_AIMING_OUT);
	}

	// Token: 0x06003285 RID: 12933 RVA: 0x00198086 File Offset: 0x00196286
	public static void ResetAimingOutTrigger(IAnimator animator)
	{
		animator.ResetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_AIMING_OUT);
	}

	// Token: 0x06003286 RID: 12934 RVA: 0x00198093 File Offset: 0x00196293
	public static void SetAmmoInChamber(IAnimator animator, float ammoInChamber)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_AMMOINCHAMBER, ammoInChamber);
	}

	// Token: 0x06003287 RID: 12935 RVA: 0x001980A1 File Offset: 0x001962A1
	public static void SetAmmoInMag(IAnimator animator, float ammoInMag)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_AMMOINMAG, ammoInMag);
	}

	// Token: 0x06003288 RID: 12936 RVA: 0x001980AF File Offset: 0x001962AF
	public static void SetMasteringReloadAborted(IAnimator animator, bool reloadAborted)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_MASTERINGRELOADABORTED, reloadAborted);
	}

	// Token: 0x06003289 RID: 12937 RVA: 0x001980BD File Offset: 0x001962BD
	public static void SetAmmoCountForRemove(IAnimator animator, float ammoInMag)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_AMMOCOUNTFORREMOVE, ammoInMag);
	}

	// Token: 0x0600328A RID: 12938 RVA: 0x001980CB File Offset: 0x001962CB
	public static void SetCharacterID(IAnimator animator, float characterID)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_CHARACTERID, characterID);
	}

	// Token: 0x0600328B RID: 12939 RVA: 0x001980D9 File Offset: 0x001962D9
	public static void SetDeflected(IAnimator animator, float deflected)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_DEFLECTED, deflected);
	}

	// Token: 0x0600328C RID: 12940 RVA: 0x001980E7 File Offset: 0x001962E7
	public static void SetEmptyLinksCount(IAnimator animator, float emptyLinksCount)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_EMPTYLINKSCOUNT, emptyLinksCount);
	}

	// Token: 0x0600328D RID: 12941 RVA: 0x001980F5 File Offset: 0x001962F5
	public static void SetFireMode(IAnimator animator, float fireMode)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_FIREMODE, fireMode);
	}

	// Token: 0x0600328E RID: 12942 RVA: 0x00198103 File Offset: 0x00196303
	public static void SetGestureIndex(IAnimator animator, float gestureIndex)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_GESTUREINDEX, gestureIndex);
	}

	// Token: 0x0600328F RID: 12943 RVA: 0x00198111 File Offset: 0x00196311
	public static void SetGripWeight(IAnimator animator, float gripWeight)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_GRIPWEIGHT, gripWeight);
	}

	// Token: 0x06003290 RID: 12944 RVA: 0x0019811F File Offset: 0x0019631F
	public static void SetIdlePosition(IAnimator animator, float idlePosition)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_IDLEPOSITION, idlePosition);
	}

	// Token: 0x06003291 RID: 12945 RVA: 0x0019812D File Offset: 0x0019632D
	public static void SetIdleVar(IAnimator animator, float idleVar)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_IDLEVAR, idleVar);
	}

	// Token: 0x06003292 RID: 12946 RVA: 0x0019813B File Offset: 0x0019633B
	public static void SetLauncherID(IAnimator animator, float launcherID)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_LAUNCHERID, launcherID);
	}

	// Token: 0x06003293 RID: 12947 RVA: 0x00198149 File Offset: 0x00196349
	public static void SetLeftHandProgress(IAnimator animator, float leftHandProgress)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_LEFTHANDPROGRESS, leftHandProgress);
	}

	// Token: 0x06003294 RID: 12948 RVA: 0x00198157 File Offset: 0x00196357
	public static void SetRadioCommand(IAnimator animator, float radioCommand)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_RADIOCOMMAND, radioCommand);
	}

	// Token: 0x06003295 RID: 12949 RVA: 0x00198165 File Offset: 0x00196365
	public static void SetRelTypeNew(IAnimator animator, float relTypeNew)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_RELTYPENEW, relTypeNew);
	}

	// Token: 0x06003296 RID: 12950 RVA: 0x00198173 File Offset: 0x00196373
	public static void SetRelTypeOld(IAnimator animator, float relTypeOld)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_RELTYPEOLD, relTypeOld);
	}

	// Token: 0x06003297 RID: 12951 RVA: 0x00198181 File Offset: 0x00196381
	public static void SetModAnimationUniqueId(IAnimator animator, int id)
	{
		animator.SetInteger(WeaponAnimationSpeedControllerClass.INT_MOD_ANIMATION_ID, id);
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_ANIMATION_MOD_ID_FLOAT, (id > 0) ? 1f : 0f);
	}

	// Token: 0x06003298 RID: 12952 RVA: 0x001981AA File Offset: 0x001963AA
	public static void SetShellsInWeapon(IAnimator animator, float shellsInWeapon)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_SHELLSINWEAPON, shellsInWeapon);
	}

	// Token: 0x06003299 RID: 12953 RVA: 0x001981B8 File Offset: 0x001963B8
	public static void SetShoulderReach(IAnimator animator, float shoulderReach)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_SHOULDERREACH, shoulderReach);
	}

	// Token: 0x0600329A RID: 12954 RVA: 0x001981C6 File Offset: 0x001963C6
	public static void SetSpeedDraw(IAnimator animator, float speedDraw)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_SPEEDDRAW, speedDraw);
	}

	// Token: 0x0600329B RID: 12955 RVA: 0x001981D4 File Offset: 0x001963D4
	public static void SetSpeedFix(IAnimator animator, float speedFix)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_SPEEDFIX, speedFix);
	}

	// Token: 0x0600329C RID: 12956 RVA: 0x001981E2 File Offset: 0x001963E2
	public static void SetSpeedReload(IAnimator animator, float speedReload)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_SPEEDRELOAD, speedReload);
	}

	// Token: 0x0600329D RID: 12957 RVA: 0x001981F0 File Offset: 0x001963F0
	public static void SetStockAnimationIndex(IAnimator animator, float stockAnimationIndex)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_STOCKANIMATIONINDEX, stockAnimationIndex);
	}

	// Token: 0x0600329E RID: 12958 RVA: 0x001981FE File Offset: 0x001963FE
	public static void SetSwingSpeed(IAnimator animator, float swingSpeed)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_SWINGSPEED, swingSpeed);
	}

	// Token: 0x0600329F RID: 12959 RVA: 0x0019820C File Offset: 0x0019640C
	public static void SetThirdPerson(IAnimator animator, float thirdPerson)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_THIRDPERSON, thirdPerson);
	}

	// Token: 0x060032A0 RID: 12960 RVA: 0x0019821A File Offset: 0x0019641A
	public static void SetUnderMod(IAnimator animator, float underMod)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_UNDERMOD, underMod);
	}

	// Token: 0x060032A1 RID: 12961 RVA: 0x00198228 File Offset: 0x00196428
	public static void SetUseTimeMultiplier(IAnimator animator, float useTimeMultiplier)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_USETIMEMULTIPLIER, useTimeMultiplier);
	}

	// Token: 0x060032A2 RID: 12962 RVA: 0x00198236 File Offset: 0x00196436
	public static void SetUnderbarrelSightingRange(IAnimator animator, float val)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_SIGHTINGRANGE, val);
	}

	// Token: 0x060032A3 RID: 12963 RVA: 0x00198244 File Offset: 0x00196444
	public static void SetWeaponLevel(IAnimator animator, float weaponLevel)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_WEAPONLEVEL, weaponLevel);
	}

	// Token: 0x060032A4 RID: 12964 RVA: 0x00198252 File Offset: 0x00196452
	public static void SetCamoraIndex(IAnimator animator, float camoraIndex)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_CAMORAINDEX, camoraIndex);
	}

	// Token: 0x060032A5 RID: 12965 RVA: 0x00198260 File Offset: 0x00196460
	public static void SetCamoraFireIndex(IAnimator animator, float camoraFireIndex)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_CAMORAFIREINDEX, camoraFireIndex);
	}

	// Token: 0x060032A6 RID: 12966 RVA: 0x0019826E File Offset: 0x0019646E
	public static void SetCamoraIndexForLoadAmmo(IAnimator animator, float camoraIndex)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_CAMORAINDEXFORLOADAMMO, camoraIndex);
	}

	// Token: 0x060032A7 RID: 12967 RVA: 0x0019827C File Offset: 0x0019647C
	public static void SetCamoraIndexWithShellForRemove(IAnimator animator, float camoraIndex)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_CAMORAINDEXWITHSHELLFORREMOVE, camoraIndex);
	}

	// Token: 0x060032A8 RID: 12968 RVA: 0x0019828A File Offset: 0x0019648A
	public static void SetCamoraIndexForUnloadAmmo(IAnimator animator, float camoraIndex)
	{
		animator.SetFloat(WeaponAnimationSpeedControllerClass.FLOAT_CAMORAINDEXFORUNLOADAMMO, camoraIndex);
	}

	// Token: 0x060032A9 RID: 12969 RVA: 0x00198298 File Offset: 0x00196498
	public static void SetAnimationVariant(IAnimator animator, int animationVariant)
	{
		animator.SetInteger(WeaponAnimationSpeedControllerClass.INT_ANIMATIONVARIANT, animationVariant);
	}

	// Token: 0x060032AA RID: 12970 RVA: 0x001982A6 File Offset: 0x001964A6
	public static void SetNextLimb(IAnimator animator, bool nextLimb)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_NEXT_LIMB, nextLimb);
	}

	// Token: 0x060032AB RID: 12971 RVA: 0x001982B4 File Offset: 0x001964B4
	public static void SetFireVar(IAnimator animator, int fireVar)
	{
		animator.SetInteger(WeaponAnimationSpeedControllerClass.INT_FIREVAR, fireVar);
	}

	// Token: 0x060032AC RID: 12972 RVA: 0x001982C2 File Offset: 0x001964C2
	public static void SetGrenadeAltFire(IAnimator animator, int grenadeAltFire)
	{
		animator.SetInteger(WeaponAnimationSpeedControllerClass.INT_GRENADEALTFIRE, grenadeAltFire);
	}

	// Token: 0x060032AD RID: 12973 RVA: 0x001982D0 File Offset: 0x001964D0
	public static void SetGrenadeFire(IAnimator animator, int grenadeFire)
	{
		animator.SetInteger(WeaponAnimationSpeedControllerClass.INT_GRENADEFIRE, grenadeFire);
	}

	// Token: 0x060032AE RID: 12974 RVA: 0x001982DE File Offset: 0x001964DE
	public static void SetLActionIndex(IAnimator animator, int lActionIndex)
	{
		animator.SetInteger(WeaponAnimationSpeedControllerClass.INT_LACTIONINDEX, lActionIndex);
	}

	// Token: 0x060032AF RID: 12975 RVA: 0x001982EC File Offset: 0x001964EC
	public static void SetPlayerState(IAnimator animator, int playerState)
	{
		animator.SetInteger(WeaponAnimationSpeedControllerClass.INT_PLAYERSTATE, playerState);
	}

	// Token: 0x060032B0 RID: 12976 RVA: 0x001982FA File Offset: 0x001964FA
	public static void SetThirdAction(IAnimator animator, int thirdAction)
	{
		animator.SetInteger(WeaponAnimationSpeedControllerClass.INT_THIRDACTION, thirdAction);
	}

	// Token: 0x060032B1 RID: 12977 RVA: 0x00198308 File Offset: 0x00196508
	public static void TriggerButterfingers(IAnimator animator)
	{
		animator.SetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_BUTTERFINGERS);
	}

	// Token: 0x060032B2 RID: 12978 RVA: 0x00198315 File Offset: 0x00196515
	public static void ResetTriggerButterfingers(IAnimator animator)
	{
		animator.ResetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_BUTTERFINGERS);
	}

	// Token: 0x060032B3 RID: 12979 RVA: 0x00198322 File Offset: 0x00196522
	public static void TriggerCheckAmmo(IAnimator animator)
	{
		animator.SetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_CHECKAMMO);
	}

	// Token: 0x060032B4 RID: 12980 RVA: 0x0019832F File Offset: 0x0019652F
	public static void ResetTriggerCheckAmmo(IAnimator animator)
	{
		animator.ResetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_CHECKAMMO);
	}

	// Token: 0x060032B5 RID: 12981 RVA: 0x0019833C File Offset: 0x0019653C
	public static void TriggerCheckChamber(IAnimator animator)
	{
		animator.SetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_CHECKCHAMBER);
	}

	// Token: 0x060032B6 RID: 12982 RVA: 0x00198349 File Offset: 0x00196549
	public static void ResetTriggerCheckChamber(IAnimator animator)
	{
		animator.ResetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_CHECKCHAMBER);
	}

	// Token: 0x060032B7 RID: 12983 RVA: 0x00198356 File Offset: 0x00196556
	public static void TriggerFiremodeCheck(IAnimator animator)
	{
		animator.SetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_FIREMODECHECK);
	}

	// Token: 0x060032B8 RID: 12984 RVA: 0x00198363 File Offset: 0x00196563
	public static void ResetTriggerFiremodeCheck(IAnimator animator)
	{
		animator.ResetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_FIREMODECHECK);
	}

	// Token: 0x060032B9 RID: 12985 RVA: 0x00198370 File Offset: 0x00196570
	public static void TriggerFiremodeSwitch(IAnimator animator)
	{
		animator.SetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_FIREMODESWITCH);
	}

	// Token: 0x060032BA RID: 12986 RVA: 0x0019837D File Offset: 0x0019657D
	public static void TriggerHammerArmed(IAnimator animator)
	{
		animator.SetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_HAMMERARMED);
	}

	// Token: 0x060032BB RID: 12987 RVA: 0x0019838A File Offset: 0x0019658A
	public static void ResetTriggerFiremodeSwitch(IAnimator animator)
	{
		animator.ResetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_FIREMODESWITCH);
	}

	// Token: 0x060032BC RID: 12988 RVA: 0x00198397 File Offset: 0x00196597
	public static void TriggerFiringBullet(IAnimator animator)
	{
		animator.SetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_FIRINGBULLET);
	}

	// Token: 0x060032BD RID: 12989 RVA: 0x001983A4 File Offset: 0x001965A4
	public static void ResetTriggerFiringBullet(IAnimator animator)
	{
		animator.ResetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_FIRINGBULLET);
	}

	// Token: 0x060032BE RID: 12990 RVA: 0x001983B1 File Offset: 0x001965B1
	public static void TriggerGesture(IAnimator animator)
	{
		animator.SetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_GESTURE);
	}

	// Token: 0x060032BF RID: 12991 RVA: 0x001983BE File Offset: 0x001965BE
	public static void ResetTriggerGesture(IAnimator animator)
	{
		animator.ResetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_GESTURE);
	}

	// Token: 0x060032C0 RID: 12992 RVA: 0x001983CB File Offset: 0x001965CB
	public static void TriggerGoMele(IAnimator animator)
	{
		animator.SetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_GOMELE);
	}

	// Token: 0x060032C1 RID: 12993 RVA: 0x001983D8 File Offset: 0x001965D8
	public static void ResetTriggerGoMele(IAnimator animator)
	{
		animator.ResetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_GOMELE);
	}

	// Token: 0x060032C2 RID: 12994 RVA: 0x001983E5 File Offset: 0x001965E5
	public static void TriggerHandReady(IAnimator animator)
	{
		animator.SetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_HANDREADY);
	}

	// Token: 0x060032C3 RID: 12995 RVA: 0x001983F2 File Offset: 0x001965F2
	public static void ResetTriggerHandReady(IAnimator animator)
	{
		animator.ResetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_HANDREADY);
	}

	// Token: 0x060032C4 RID: 12996 RVA: 0x001983FF File Offset: 0x001965FF
	public static void TriggerIdleTime(IAnimator animator)
	{
		animator.SetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_IDLETIME);
	}

	// Token: 0x060032C5 RID: 12997 RVA: 0x0019840C File Offset: 0x0019660C
	public static void ResetTriggerIdleTime(IAnimator animator)
	{
		animator.ResetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_IDLETIME);
	}

	// Token: 0x060032C6 RID: 12998 RVA: 0x00198419 File Offset: 0x00196619
	public static void TriggerLook(IAnimator animator)
	{
		animator.SetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_LOOK);
	}

	// Token: 0x060032C7 RID: 12999 RVA: 0x00198426 File Offset: 0x00196626
	public static void ResetTriggerLook(IAnimator animator)
	{
		animator.ResetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_LOOK);
	}

	// Token: 0x060032C8 RID: 13000 RVA: 0x00198433 File Offset: 0x00196633
	public static void TriggerMagInFromInv(IAnimator animator)
	{
		animator.SetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_MAGINFROMINV);
	}

	// Token: 0x060032C9 RID: 13001 RVA: 0x00198440 File Offset: 0x00196640
	public static void ResetTriggerMagInFromInv(IAnimator animator)
	{
		animator.ResetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_MAGINFROMINV);
	}

	// Token: 0x060032CA RID: 13002 RVA: 0x0019844D File Offset: 0x0019664D
	public static void TriggerMagOutFromInv(IAnimator animator)
	{
		animator.SetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_MAGOUTFROMINV);
	}

	// Token: 0x060032CB RID: 13003 RVA: 0x0019845A File Offset: 0x0019665A
	public static void ResetTriggerMagOutFromInv(IAnimator animator)
	{
		animator.ResetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_MAGOUTFROMINV);
	}

	// Token: 0x060032CC RID: 13004 RVA: 0x00198467 File Offset: 0x00196667
	public static void TriggerMagSwapEnd(IAnimator animator)
	{
		animator.SetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_MAGSWAPEND);
	}

	// Token: 0x060032CD RID: 13005 RVA: 0x00198474 File Offset: 0x00196674
	public static void ResetTriggerMagSwapEnd(IAnimator animator)
	{
		animator.ResetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_MAGSWAPEND);
	}

	// Token: 0x060032CE RID: 13006 RVA: 0x00198481 File Offset: 0x00196681
	public static void TriggerModSwitch(IAnimator animator)
	{
		animator.SetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_MODSWITCH);
	}

	// Token: 0x060032CF RID: 13007 RVA: 0x0019848E File Offset: 0x0019668E
	public static void ResetTriggerModSwitch(IAnimator animator)
	{
		animator.ResetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_MODSWITCH);
	}

	// Token: 0x060032D0 RID: 13008 RVA: 0x0019849B File Offset: 0x0019669B
	public static void TriggerRadio(IAnimator animator)
	{
		animator.SetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_RADIO);
	}

	// Token: 0x060032D1 RID: 13009 RVA: 0x001984A8 File Offset: 0x001966A8
	public static void ResetTriggerRadio(IAnimator animator)
	{
		animator.ResetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_RADIO);
	}

	// Token: 0x060032D2 RID: 13010 RVA: 0x001984B5 File Offset: 0x001966B5
	public static void TriggerReload(IAnimator animator)
	{
		animator.SetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_RELOAD);
	}

	// Token: 0x060032D3 RID: 13011 RVA: 0x001984C2 File Offset: 0x001966C2
	public static void ResetTriggerReload(IAnimator animator)
	{
		animator.ResetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_RELOAD);
	}

	// Token: 0x060032D4 RID: 13012 RVA: 0x001984CF File Offset: 0x001966CF
	public static void TriggerReloadFast(IAnimator animator)
	{
		animator.SetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_RELOADFAST);
	}

	// Token: 0x060032D5 RID: 13013 RVA: 0x001984DC File Offset: 0x001966DC
	public static void ResetTriggerReloadFast(IAnimator animator)
	{
		animator.ResetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_RELOADFAST);
	}

	// Token: 0x060032D6 RID: 13014 RVA: 0x001984E9 File Offset: 0x001966E9
	public static void TriggerStockSwitch(IAnimator animator)
	{
		animator.SetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_STOCKSWITCH);
	}

	// Token: 0x060032D7 RID: 13015 RVA: 0x001984F6 File Offset: 0x001966F6
	public static void ResetTriggerStockSwitch(IAnimator animator)
	{
		animator.ResetTrigger(WeaponAnimationSpeedControllerClass.TRIGGER_STOCKSWITCH);
	}

	// Token: 0x060032D8 RID: 13016 RVA: 0x00198503 File Offset: 0x00196703
	public static void SetBipod(IAnimator animator, bool value)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_BIPOD, value);
	}

	// Token: 0x060032D9 RID: 13017 RVA: 0x00198511 File Offset: 0x00196711
	public static void SetMounted(IAnimator animator, bool value)
	{
		animator.SetBool(WeaponAnimationSpeedControllerClass.BOOL_MOUNTED, value);
	}

	// Token: 0x060032DA RID: 13018 RVA: 0x0019851F File Offset: 0x0019671F
	public static bool GetBoolActive(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_ACTIVE);
	}

	// Token: 0x060032DB RID: 13019 RVA: 0x0019852C File Offset: 0x0019672C
	public static bool GetBoolAddAmmoInChamber(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_ADDAMMOINCHAMBER);
	}

	// Token: 0x060032DC RID: 13020 RVA: 0x00198539 File Offset: 0x00196739
	public static bool GetBoolAddAmmoInMag(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_ADDAMMOINMAG);
	}

	// Token: 0x060032DD RID: 13021 RVA: 0x00198546 File Offset: 0x00196746
	public static bool GetBoolAltFire(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_ALTFIRE);
	}

	// Token: 0x060032DE RID: 13022 RVA: 0x00198553 File Offset: 0x00196753
	public static bool GetBoolArm(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_ARM);
	}

	// Token: 0x060032DF RID: 13023 RVA: 0x00198560 File Offset: 0x00196760
	public static bool GetBoolArmed(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_ARMED);
	}

	// Token: 0x060032E0 RID: 13024 RVA: 0x0019856D File Offset: 0x0019676D
	public static bool GetBoolBoltActionReload(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_BOLTACTIONRELOAD);
	}

	// Token: 0x060032E1 RID: 13025 RVA: 0x0019857A File Offset: 0x0019677A
	public static bool GetBoolBoltCatch(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_BOLTCATCH);
	}

	// Token: 0x060032E2 RID: 13026 RVA: 0x00198587 File Offset: 0x00196787
	public static bool GetBoolCanReload(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_CANRELOAD);
	}

	// Token: 0x060032E3 RID: 13027 RVA: 0x00198594 File Offset: 0x00196794
	public static bool GetBoolDelAmmoChamber(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_DELAMMOCHAMBER);
	}

	// Token: 0x060032E4 RID: 13028 RVA: 0x001985A1 File Offset: 0x001967A1
	public static bool GetBoolDelAmmoFromMag(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_DELAMMOFROMMAG);
	}

	// Token: 0x060032E5 RID: 13029 RVA: 0x001985AE File Offset: 0x001967AE
	public static bool GetBoolDisarm(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_DISARM);
	}

	// Token: 0x060032E6 RID: 13030 RVA: 0x001985BB File Offset: 0x001967BB
	public static bool GetBoolDischarge(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_DISCHARGE);
	}

	// Token: 0x060032E7 RID: 13031 RVA: 0x001985C8 File Offset: 0x001967C8
	public static bool GetBoolFastHide(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_FASTHIDE);
	}

	// Token: 0x060032E8 RID: 13032 RVA: 0x001985D5 File Offset: 0x001967D5
	public static bool GetBoolFire(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_FIRE);
	}

	// Token: 0x060032E9 RID: 13033 RVA: 0x001985E2 File Offset: 0x001967E2
	public static bool GetBoolGrip(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_GRIP);
	}

	// Token: 0x060032EA RID: 13034 RVA: 0x001985EF File Offset: 0x001967EF
	public static bool GetBoolHvat(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_HVAT);
	}

	// Token: 0x060032EB RID: 13035 RVA: 0x001985FC File Offset: 0x001967FC
	public static bool GetBoolIdle(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_IDLE);
	}

	// Token: 0x060032EC RID: 13036 RVA: 0x00198609 File Offset: 0x00196809
	public static bool GetBoolIncompatibleAmmo(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_INCOMPATIBLEAMMO);
	}

	// Token: 0x060032ED RID: 13037 RVA: 0x00198616 File Offset: 0x00196816
	public static bool GetBoolInventory(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_INVENTORY);
	}

	// Token: 0x060032EE RID: 13038 RVA: 0x00198623 File Offset: 0x00196823
	public static bool GetBoolIsExternalMag(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_ISEXTERNALMAG);
	}

	// Token: 0x060032EF RID: 13039 RVA: 0x00198630 File Offset: 0x00196830
	public static bool GetBoolLauncherReady(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_LAUNCHERREADY);
	}

	// Token: 0x060032F0 RID: 13040 RVA: 0x0019863D File Offset: 0x0019683D
	public static bool GetBoolLoadOne(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_LOADONE);
	}

	// Token: 0x060032F1 RID: 13041 RVA: 0x0019864A File Offset: 0x0019684A
	public static bool GetBoolMagFull(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_MAGFULL);
	}

	// Token: 0x060032F2 RID: 13042 RVA: 0x00198657 File Offset: 0x00196857
	public static bool GetBoolMagIn(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_MAGIN);
	}

	// Token: 0x060032F3 RID: 13043 RVA: 0x00198664 File Offset: 0x00196864
	public static bool GetBoolMagInWeapon(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_MAGINWEAPON);
	}

	// Token: 0x060032F4 RID: 13044 RVA: 0x00198671 File Offset: 0x00196871
	public static bool GetBoolMagOut(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_MAGOUT);
	}

	// Token: 0x060032F5 RID: 13045 RVA: 0x0019867E File Offset: 0x0019687E
	public static bool GetBoolMagSwap(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_MAGSWAP);
	}

	// Token: 0x060032F6 RID: 13046 RVA: 0x0019868B File Offset: 0x0019688B
	public static bool GetBoolModSet(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_MODSET);
	}

	// Token: 0x060032F7 RID: 13047 RVA: 0x00198698 File Offset: 0x00196898
	public static bool GetBoolOffBoltCatch(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_OFFBOLTCATCH);
	}

	// Token: 0x060032F8 RID: 13048 RVA: 0x001986A5 File Offset: 0x001968A5
	public static bool GetBoolOnBoltCatch(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_ONBOLTCATCH);
	}

	// Token: 0x060032F9 RID: 13049 RVA: 0x001986B2 File Offset: 0x001968B2
	public static bool GetBoolPatrol(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_PATROL);
	}

	// Token: 0x060032FA RID: 13050 RVA: 0x001986BF File Offset: 0x001968BF
	public static bool GetBoolQuickFire(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_QUICKFIRE);
	}

	// Token: 0x060032FB RID: 13051 RVA: 0x001986CC File Offset: 0x001968CC
	public static bool GetBoolSetFiremode0(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_SETFIREMODE0);
	}

	// Token: 0x060032FC RID: 13052 RVA: 0x001986D9 File Offset: 0x001968D9
	public static bool GetBoolSetFiremode1(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_SETFIREMODE1);
	}

	// Token: 0x060032FD RID: 13053 RVA: 0x001986E6 File Offset: 0x001968E6
	public static bool GetBoolShellEject(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_SHELLEJECT);
	}

	// Token: 0x060032FE RID: 13054 RVA: 0x001986F3 File Offset: 0x001968F3
	public static bool GetBoolStockFolded(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_STOCKFOLDED);
	}

	// Token: 0x060032FF RID: 13055 RVA: 0x00198700 File Offset: 0x00196900
	public static bool GetBoolUseLeftHand(IAnimator animator)
	{
		return animator.GetBool(WeaponAnimationSpeedControllerClass.BOOL_USELEFTHAND);
	}

	// Token: 0x06003300 RID: 13056 RVA: 0x0019870D File Offset: 0x0019690D
	public static float GetFloatAim_angle(IAnimator animator)
	{
		return animator.GetFloat(WeaponAnimationSpeedControllerClass.FLOAT_AIM_ANGLE);
	}

	// Token: 0x06003301 RID: 13057 RVA: 0x0019871A File Offset: 0x0019691A
	public static float GetFloatAmmoInChamber(IAnimator animator)
	{
		return animator.GetFloat(WeaponAnimationSpeedControllerClass.FLOAT_AMMOINCHAMBER);
	}

	// Token: 0x06003302 RID: 13058 RVA: 0x00198727 File Offset: 0x00196927
	public static float GetFloatAmmoInMag(IAnimator animator)
	{
		return animator.GetFloat(WeaponAnimationSpeedControllerClass.FLOAT_AMMOINMAG);
	}

	// Token: 0x06003303 RID: 13059 RVA: 0x00198734 File Offset: 0x00196934
	public static float GetFloatCharacterID(IAnimator animator)
	{
		return animator.GetFloat(WeaponAnimationSpeedControllerClass.FLOAT_CHARACTERID);
	}

	// Token: 0x06003304 RID: 13060 RVA: 0x00198741 File Offset: 0x00196941
	public static float GetFloatDeflected(IAnimator animator)
	{
		return animator.GetFloat(WeaponAnimationSpeedControllerClass.FLOAT_DEFLECTED);
	}

	// Token: 0x06003305 RID: 13061 RVA: 0x0019874E File Offset: 0x0019694E
	public static float GetFloatEmptyLinksCount(IAnimator animator)
	{
		return animator.GetFloat(WeaponAnimationSpeedControllerClass.FLOAT_EMPTYLINKSCOUNT);
	}

	// Token: 0x06003306 RID: 13062 RVA: 0x0019875B File Offset: 0x0019695B
	public static float GetFloatFireMode(IAnimator animator)
	{
		return animator.GetFloat(WeaponAnimationSpeedControllerClass.FLOAT_FIREMODE);
	}

	// Token: 0x06003307 RID: 13063 RVA: 0x00198768 File Offset: 0x00196968
	public static float GetFloatGestureIndex(IAnimator animator)
	{
		return animator.GetFloat(WeaponAnimationSpeedControllerClass.FLOAT_GESTUREINDEX);
	}

	// Token: 0x06003308 RID: 13064 RVA: 0x00198775 File Offset: 0x00196975
	public static float GetFloatGripWeight(IAnimator animator)
	{
		return animator.GetFloat(WeaponAnimationSpeedControllerClass.FLOAT_GRIPWEIGHT);
	}

	// Token: 0x06003309 RID: 13065 RVA: 0x00198782 File Offset: 0x00196982
	public static float GetFloatIdlePosition(IAnimator animator)
	{
		return animator.GetFloat(WeaponAnimationSpeedControllerClass.FLOAT_IDLEPOSITION);
	}

	// Token: 0x0600330A RID: 13066 RVA: 0x0019878F File Offset: 0x0019698F
	public static float GetFloatIdleVar(IAnimator animator)
	{
		return animator.GetFloat(WeaponAnimationSpeedControllerClass.FLOAT_IDLEVAR);
	}

	// Token: 0x0600330B RID: 13067 RVA: 0x0019879C File Offset: 0x0019699C
	public static float GetFloatLauncherID(IAnimator animator)
	{
		return animator.GetFloat(WeaponAnimationSpeedControllerClass.FLOAT_LAUNCHERID);
	}

	// Token: 0x0600330C RID: 13068 RVA: 0x001987A9 File Offset: 0x001969A9
	public static float GetFloatLeftHandProgress(IAnimator animator)
	{
		return animator.GetFloat(WeaponAnimationSpeedControllerClass.FLOAT_LEFTHANDPROGRESS);
	}

	// Token: 0x0600330D RID: 13069 RVA: 0x001987B6 File Offset: 0x001969B6
	public static float GetFloatRadioCommand(IAnimator animator)
	{
		return animator.GetFloat(WeaponAnimationSpeedControllerClass.FLOAT_RADIOCOMMAND);
	}

	// Token: 0x0600330E RID: 13070 RVA: 0x001987C3 File Offset: 0x001969C3
	public static float GetFloatRelTypeNew(IAnimator animator)
	{
		return animator.GetFloat(WeaponAnimationSpeedControllerClass.FLOAT_RELTYPENEW);
	}

	// Token: 0x0600330F RID: 13071 RVA: 0x001987D0 File Offset: 0x001969D0
	public static float GetFloatRelTypeOld(IAnimator animator)
	{
		return animator.GetFloat(WeaponAnimationSpeedControllerClass.FLOAT_RELTYPEOLD);
	}

	// Token: 0x06003310 RID: 13072 RVA: 0x001987DD File Offset: 0x001969DD
	public static float GetFloatShellsInWeapon(IAnimator animator)
	{
		return animator.GetFloat(WeaponAnimationSpeedControllerClass.FLOAT_SHELLSINWEAPON);
	}

	// Token: 0x06003311 RID: 13073 RVA: 0x001987EA File Offset: 0x001969EA
	public static float GetFloatShoulderReach(IAnimator animator)
	{
		return animator.GetFloat(WeaponAnimationSpeedControllerClass.FLOAT_SHOULDERREACH);
	}

	// Token: 0x06003312 RID: 13074 RVA: 0x001987F7 File Offset: 0x001969F7
	public static float GetFloatSpeedDraw(IAnimator animator)
	{
		return animator.GetFloat(WeaponAnimationSpeedControllerClass.FLOAT_SPEEDDRAW);
	}

	// Token: 0x06003313 RID: 13075 RVA: 0x00198804 File Offset: 0x00196A04
	public static float GetFloatSpeedFix(IAnimator animator)
	{
		return animator.GetFloat(WeaponAnimationSpeedControllerClass.FLOAT_SPEEDFIX);
	}

	// Token: 0x06003314 RID: 13076 RVA: 0x00198811 File Offset: 0x00196A11
	public static float GetFloatSpeedReload(IAnimator animator)
	{
		return animator.GetFloat(WeaponAnimationSpeedControllerClass.FLOAT_SPEEDRELOAD);
	}

	// Token: 0x06003315 RID: 13077 RVA: 0x0019881E File Offset: 0x00196A1E
	public static float GetFloatStockAnimationIndex(IAnimator animator)
	{
		return animator.GetFloat(WeaponAnimationSpeedControllerClass.FLOAT_STOCKANIMATIONINDEX);
	}

	// Token: 0x06003316 RID: 13078 RVA: 0x0019882B File Offset: 0x00196A2B
	public static float GetFloatSwingSpeed(IAnimator animator)
	{
		return animator.GetFloat(WeaponAnimationSpeedControllerClass.FLOAT_SWINGSPEED);
	}

	// Token: 0x06003317 RID: 13079 RVA: 0x00198838 File Offset: 0x00196A38
	public static float GetFloatThirdPerson(IAnimator animator)
	{
		return animator.GetFloat(WeaponAnimationSpeedControllerClass.FLOAT_THIRDPERSON);
	}

	// Token: 0x06003318 RID: 13080 RVA: 0x00198845 File Offset: 0x00196A45
	public static float GetFloatUnderMod(IAnimator animator)
	{
		return animator.GetFloat(WeaponAnimationSpeedControllerClass.FLOAT_UNDERMOD);
	}

	// Token: 0x06003319 RID: 13081 RVA: 0x00198852 File Offset: 0x00196A52
	public static float GetFloatUseTimeMultiplier(IAnimator animator)
	{
		return animator.GetFloat(WeaponAnimationSpeedControllerClass.FLOAT_USETIMEMULTIPLIER);
	}

	// Token: 0x0600331A RID: 13082 RVA: 0x0019885F File Offset: 0x00196A5F
	public static float GetFloatWeaponLevel(IAnimator animator)
	{
		return animator.GetFloat(WeaponAnimationSpeedControllerClass.FLOAT_WEAPONLEVEL);
	}

	// Token: 0x0600331B RID: 13083 RVA: 0x0019886C File Offset: 0x00196A6C
	public static int GetIntAnimationVariant(IAnimator animator)
	{
		return animator.GetInteger(WeaponAnimationSpeedControllerClass.INT_ANIMATIONVARIANT);
	}

	// Token: 0x0600331C RID: 13084 RVA: 0x00198879 File Offset: 0x00196A79
	public static int GetIntFireVar(IAnimator animator)
	{
		return animator.GetInteger(WeaponAnimationSpeedControllerClass.INT_FIREVAR);
	}

	// Token: 0x0600331D RID: 13085 RVA: 0x00198886 File Offset: 0x00196A86
	public static int GetIntGrenadeAltFire(IAnimator animator)
	{
		return animator.GetInteger(WeaponAnimationSpeedControllerClass.INT_GRENADEALTFIRE);
	}

	// Token: 0x0600331E RID: 13086 RVA: 0x00198893 File Offset: 0x00196A93
	public static int GetIntGrenadeFire(IAnimator animator)
	{
		return animator.GetInteger(WeaponAnimationSpeedControllerClass.INT_GRENADEFIRE);
	}

	// Token: 0x0600331F RID: 13087 RVA: 0x001988A0 File Offset: 0x00196AA0
	public static int GetIntLActionIndex(IAnimator animator)
	{
		return animator.GetInteger(WeaponAnimationSpeedControllerClass.INT_LACTIONINDEX);
	}

	// Token: 0x06003320 RID: 13088 RVA: 0x001988AD File Offset: 0x00196AAD
	public static int GetIntPlayerState(IAnimator animator)
	{
		return animator.GetInteger(WeaponAnimationSpeedControllerClass.INT_PLAYERSTATE);
	}

	// Token: 0x06003321 RID: 13089 RVA: 0x001988BA File Offset: 0x00196ABA
	public static int GetIntThirdAction(IAnimator animator)
	{
		return animator.GetInteger(WeaponAnimationSpeedControllerClass.INT_THIRDACTION);
	}

	// Token: 0x06003322 RID: 13090 RVA: 0x001988C7 File Offset: 0x00196AC7
	public static float GetCamoraIndex(IAnimator animator)
	{
		return (float)animator.GetInteger(WeaponAnimationSpeedControllerClass.FLOAT_CAMORAINDEX);
	}

	// Token: 0x06003323 RID: 13091 RVA: 0x001988D5 File Offset: 0x00196AD5
	public static int GetSightingRange(IAnimator animator)
	{
		return animator.GetInteger(WeaponAnimationSpeedControllerClass.FLOAT_SIGHTINGRANGE);
	}

	// Token: 0x0400276B RID: 10091
	public static readonly int BOOL_ACTIVE = Animator.StringToHash("Active");

	// Token: 0x0400276C RID: 10092
	public static readonly int BOOL_ADDAMMOINCHAMBER = Animator.StringToHash("AddAmmoInChamber");

	// Token: 0x0400276D RID: 10093
	public static readonly int BOOL_ADDAMMOINMAG = Animator.StringToHash("AddAmmoInMag");

	// Token: 0x0400276E RID: 10094
	public static readonly int BOOL_ALTFIRE = Animator.StringToHash("AltFire");

	// Token: 0x0400276F RID: 10095
	public static readonly int BOOL_ARM = Animator.StringToHash("Arm");

	// Token: 0x04002770 RID: 10096
	public static readonly int BOOL_ARMED = Animator.StringToHash("Armed");

	// Token: 0x04002771 RID: 10097
	public static readonly int BOOL_BOLTACTIONRELOAD = Animator.StringToHash("BoltActionReload");

	// Token: 0x04002772 RID: 10098
	public static readonly int BOOL_BOLTCATCH = Animator.StringToHash("BoltCatch");

	// Token: 0x04002773 RID: 10099
	public static readonly int BOOL_CANRELOAD = Animator.StringToHash("CanReload");

	// Token: 0x04002774 RID: 10100
	public static readonly int BOOL_DELAMMOCHAMBER = Animator.StringToHash("DelAmmoChamber");

	// Token: 0x04002775 RID: 10101
	public static readonly int BOOL_DELAMMOFROMMAG = Animator.StringToHash("DelAmmoFromMag");

	// Token: 0x04002776 RID: 10102
	public static readonly int BOOL_DISARM = Animator.StringToHash("Disarm");

	// Token: 0x04002777 RID: 10103
	public static readonly int BOOL_DISCHARGE = Animator.StringToHash("Discharge");

	// Token: 0x04002778 RID: 10104
	public static readonly int BOOL_FASTHIDE = Animator.StringToHash("FastHide");

	// Token: 0x04002779 RID: 10105
	public static readonly int BOOL_FIRE = Animator.StringToHash("Fire");

	// Token: 0x0400277A RID: 10106
	public static readonly int BOOL_SPRINT = Animator.StringToHash("Sprint");

	// Token: 0x0400277B RID: 10107
	public static readonly int BOOL_GRIP = Animator.StringToHash("Grip");

	// Token: 0x0400277C RID: 10108
	public static readonly int BOOL_HVAT = Animator.StringToHash("Hvat");

	// Token: 0x0400277D RID: 10109
	public static readonly int BOOL_IDLE = Animator.StringToHash("Idle");

	// Token: 0x0400277E RID: 10110
	public static readonly int BOOL_INCOMPATIBLEAMMO = Animator.StringToHash("IncompatibleAmmo");

	// Token: 0x0400277F RID: 10111
	public static readonly int BOOL_INVENTORY = Animator.StringToHash("Inventory");

	// Token: 0x04002780 RID: 10112
	public static readonly int BOOL_ISEXTERNALMAG = Animator.StringToHash("IsExternalMag");

	// Token: 0x04002781 RID: 10113
	public static readonly int BOOL_LAUNCHERREADY = Animator.StringToHash("LauncherReady");

	// Token: 0x04002782 RID: 10114
	public static readonly int BOOL_LOADONE = Animator.StringToHash("LoadOne");

	// Token: 0x04002783 RID: 10115
	public static readonly int BOOL_MAGFULL = Animator.StringToHash("MagFull");

	// Token: 0x04002784 RID: 10116
	public static readonly int BOOL_MAGIN = Animator.StringToHash("MagIn");

	// Token: 0x04002785 RID: 10117
	public static readonly int BOOL_MAGINWEAPON = Animator.StringToHash("MagInWeapon");

	// Token: 0x04002786 RID: 10118
	public static readonly int FLOAT_MAGINWEAPONFLOAT = Animator.StringToHash("MagInWeaponFloat");

	// Token: 0x04002787 RID: 10119
	public static readonly int BOOL_MAGOUT = Animator.StringToHash("MagOut");

	// Token: 0x04002788 RID: 10120
	public static readonly int BOOL_MAGSWAP = Animator.StringToHash("MagSwap");

	// Token: 0x04002789 RID: 10121
	public static readonly int BOOL_MODSET = Animator.StringToHash("ModSet");

	// Token: 0x0400278A RID: 10122
	public static readonly int BOOL_OFFBOLTCATCH = Animator.StringToHash("OffBoltCatch");

	// Token: 0x0400278B RID: 10123
	public static readonly int BOOL_ONBOLTCATCH = Animator.StringToHash("OnBoltCatch");

	// Token: 0x0400278C RID: 10124
	public static readonly int BOOL_PATROL = Animator.StringToHash("Patrol");

	// Token: 0x0400278D RID: 10125
	public static readonly int BOOL_QUICKFIRE = Animator.StringToHash("QuickFire");

	// Token: 0x0400278E RID: 10126
	public static readonly int BOOL_SETFIREMODE0 = Animator.StringToHash("SetFiremode0");

	// Token: 0x0400278F RID: 10127
	public static readonly int BOOL_SETFIREMODE1 = Animator.StringToHash("SetFiremode1");

	// Token: 0x04002790 RID: 10128
	public static readonly int BOOL_SHELLEJECT = Animator.StringToHash("ShellEject");

	// Token: 0x04002791 RID: 10129
	public static readonly int BOOL_STOCKFOLDED = Animator.StringToHash("StockFolded");

	// Token: 0x04002792 RID: 10130
	public static readonly int BOOL_USELEFTHAND = Animator.StringToHash("UseLeftHand");

	// Token: 0x04002793 RID: 10131
	public static readonly int BOOL_RECHAMBER = Animator.StringToHash("Rechamber");

	// Token: 0x04002794 RID: 10132
	public static readonly int BOOL_MALFUNCTIONREPAIR = Animator.StringToHash("MalfunctionRepair");

	// Token: 0x04002795 RID: 10133
	public static readonly int BOOL_MISFIRESLIDE_UNKNOWN = Animator.StringToHash("MisfireSlideUnknown");

	// Token: 0x04002796 RID: 10134
	public static readonly int BOOL_ROLLCYLINDER = Animator.StringToHash("RollCylinder");

	// Token: 0x04002797 RID: 10135
	public static readonly int BOOL_ROLLTOZEROCAMORA = Animator.StringToHash("RollToZeroCamora");

	// Token: 0x04002798 RID: 10136
	public static readonly int BOOL_MASTERINGRELOADABORTED = Animator.StringToHash("MasteringReloadAborted");

	// Token: 0x04002799 RID: 10137
	public static readonly int BOOL_FIREMODE_SPRINT = Animator.StringToHash("FiremodeSprint");

	// Token: 0x0400279A RID: 10138
	public static readonly int FLOAT_DOUBLEACTION = Animator.StringToHash("DoubleActionFireModeFloat");

	// Token: 0x0400279B RID: 10139
	public static readonly int FLOAT_AIM_ANGLE = Animator.StringToHash("Aim_angle");

	// Token: 0x0400279C RID: 10140
	public static readonly int FLOAT_AMMOINCHAMBER = Animator.StringToHash("AmmoInChamber");

	// Token: 0x0400279D RID: 10141
	public static readonly int FLOAT_AMMOINMAG = Animator.StringToHash("AmmoInMag");

	// Token: 0x0400279E RID: 10142
	public static readonly int FLOAT_AMMOCOUNTFORREMOVE = Animator.StringToHash("AmmoCountForRemove");

	// Token: 0x0400279F RID: 10143
	public static readonly int FLOAT_CHARACTERID = Animator.StringToHash("CharacterID");

	// Token: 0x040027A0 RID: 10144
	public static readonly int FLOAT_DEFLECTED = Animator.StringToHash("Deflected");

	// Token: 0x040027A1 RID: 10145
	public static readonly int FLOAT_EMPTYLINKSCOUNT = Animator.StringToHash("EmptyLinksCount");

	// Token: 0x040027A2 RID: 10146
	public static readonly int FLOAT_FIREMODE = Animator.StringToHash("FireMode");

	// Token: 0x040027A3 RID: 10147
	public static readonly int FLOAT_GESTUREINDEX = Animator.StringToHash("GestureIndex");

	// Token: 0x040027A4 RID: 10148
	public static readonly int FLOAT_GRIPWEIGHT = Animator.StringToHash("GripWeight");

	// Token: 0x040027A5 RID: 10149
	public static readonly int FLOAT_IDLEPOSITION = Animator.StringToHash("IdlePosition");

	// Token: 0x040027A6 RID: 10150
	public static readonly int FLOAT_IDLEVAR = Animator.StringToHash("IdleVar");

	// Token: 0x040027A7 RID: 10151
	public static readonly int FLOAT_LAUNCHERID = Animator.StringToHash("LauncherID");

	// Token: 0x040027A8 RID: 10152
	public static readonly int FLOAT_LEFTHANDPROGRESS = Animator.StringToHash("LeftHandProgress");

	// Token: 0x040027A9 RID: 10153
	public static readonly int FLOAT_RADIOCOMMAND = Animator.StringToHash("RadioCommand");

	// Token: 0x040027AA RID: 10154
	public static readonly int FLOAT_RELTYPENEW = Animator.StringToHash("RelTypeNew");

	// Token: 0x040027AB RID: 10155
	public static readonly int FLOAT_RELTYPEOLD = Animator.StringToHash("RelTypeOld");

	// Token: 0x040027AC RID: 10156
	public static readonly int FLOAT_SHELLSINWEAPON = Animator.StringToHash("ShellsInWeapon");

	// Token: 0x040027AD RID: 10157
	public static readonly int FLOAT_SHOULDERREACH = Animator.StringToHash("ShoulderReach");

	// Token: 0x040027AE RID: 10158
	public static readonly int FLOAT_SPEEDDRAW = Animator.StringToHash("SpeedDraw");

	// Token: 0x040027AF RID: 10159
	public static readonly int FLOAT_SPEEDFIX = Animator.StringToHash("SpeedFix");

	// Token: 0x040027B0 RID: 10160
	public static readonly int FLOAT_SPEEDRELOAD = Animator.StringToHash("SpeedReload");

	// Token: 0x040027B1 RID: 10161
	public static readonly int FLOAT_STOCKANIMATIONINDEX = Animator.StringToHash("StockAnimationIndex");

	// Token: 0x040027B2 RID: 10162
	public static readonly int FLOAT_SWINGSPEED = Animator.StringToHash("SwingSpeed");

	// Token: 0x040027B3 RID: 10163
	public static readonly int FLOAT_THIRDPERSON = Animator.StringToHash("ThirdPerson");

	// Token: 0x040027B4 RID: 10164
	public static readonly int FLOAT_UNDERMOD = Animator.StringToHash("UnderMod");

	// Token: 0x040027B5 RID: 10165
	public static readonly int FLOAT_USETIMEMULTIPLIER = Animator.StringToHash("UseTimeMultiplier");

	// Token: 0x040027B6 RID: 10166
	public static readonly int FLOAT_WEAPONLEVEL = Animator.StringToHash("WeaponLevel");

	// Token: 0x040027B7 RID: 10167
	public static readonly int FLOAT_CHAMBERINDEX = Animator.StringToHash("ChamberIndex");

	// Token: 0x040027B8 RID: 10168
	public static readonly int FLOAT_CHAMBERINDEX_WITH_SHELL = Animator.StringToHash("ChamberIndexWithShell");

	// Token: 0x040027B9 RID: 10169
	public static readonly int FLOAT_CAMORAINDEX = Animator.StringToHash("CamoraIndex");

	// Token: 0x040027BA RID: 10170
	public static readonly int FLOAT_CAMORAINDEXFORLOADAMMO = Animator.StringToHash("CamoraIndexForLoadAmmo");

	// Token: 0x040027BB RID: 10171
	public static readonly int FLOAT_CAMORAINDEXWITHSHELLFORREMOVE = Animator.StringToHash("CamoraIndexWithShellForRemove");

	// Token: 0x040027BC RID: 10172
	public static readonly int FLOAT_CAMORAINDEXFORUNLOADAMMO = Animator.StringToHash("CamoraIndexForRemoveAmmo");

	// Token: 0x040027BD RID: 10173
	public static readonly int FLOAT_CAMORAFIREINDEX = Animator.StringToHash("CamoraFireIndex");

	// Token: 0x040027BE RID: 10174
	public static readonly int FLOAT_SIGHTINGRANGE = Animator.StringToHash("SightingRange");

	// Token: 0x040027BF RID: 10175
	public static readonly int FLOAT_ANIMATION_MOD_ID_FLOAT = Animator.StringToHash("UniqueAnimationModIdFloat");

	// Token: 0x040027C0 RID: 10176
	public static readonly int INT_ANIMATIONVARIANT = Animator.StringToHash("AnimationVariant");

	// Token: 0x040027C1 RID: 10177
	public static readonly int BOOL_NEXT_LIMB = Animator.StringToHash("NextLimb");

	// Token: 0x040027C2 RID: 10178
	public static readonly int INT_FIREVAR = Animator.StringToHash("FireVar");

	// Token: 0x040027C3 RID: 10179
	public static readonly int INT_GRENADEALTFIRE = Animator.StringToHash("GrenadeAltFire");

	// Token: 0x040027C4 RID: 10180
	public static readonly int INT_GRENADEFIRE = Animator.StringToHash("GrenadeFire");

	// Token: 0x040027C5 RID: 10181
	public static readonly int INT_LACTIONINDEX = Animator.StringToHash("LActionIndex");

	// Token: 0x040027C6 RID: 10182
	public static readonly int INT_PLAYERSTATE = Animator.StringToHash("PlayerState");

	// Token: 0x040027C7 RID: 10183
	public static readonly int INT_THIRDACTION = Animator.StringToHash("ThirdAction");

	// Token: 0x040027C8 RID: 10184
	public static readonly int INT_MALFUNCTION = Animator.StringToHash("Malfunction");

	// Token: 0x040027C9 RID: 10185
	public static readonly int INT_MALFTYPE = Animator.StringToHash("MalfType");

	// Token: 0x040027CA RID: 10186
	public static readonly int INT_MOD_ANIMATION_ID = Animator.StringToHash("UniqueAnimationModId");

	// Token: 0x040027CB RID: 10187
	public static readonly int TRIGGER_BUTTERFINGERS = Animator.StringToHash("Butterfingers");

	// Token: 0x040027CC RID: 10188
	public static readonly int TRIGGER_CHECKAMMO = Animator.StringToHash("CheckAmmo");

	// Token: 0x040027CD RID: 10189
	public static readonly int TRIGGER_CHECKCHAMBER = Animator.StringToHash("CheckChamber");

	// Token: 0x040027CE RID: 10190
	public static readonly int TRIGGER_FIREMODECHECK = Animator.StringToHash("FiremodeCheck");

	// Token: 0x040027CF RID: 10191
	public static readonly int TRIGGER_FIREMODESWITCH = Animator.StringToHash("FiremodeSwitch");

	// Token: 0x040027D0 RID: 10192
	public static readonly int TRIGGER_HAMMERARMED = Animator.StringToHash("HammerArmed");

	// Token: 0x040027D1 RID: 10193
	public static readonly int TRIGGER_FIRINGBULLET = Animator.StringToHash("FiringBullet");

	// Token: 0x040027D2 RID: 10194
	public static readonly int TRIGGER_GESTURE = Animator.StringToHash("Gesture");

	// Token: 0x040027D3 RID: 10195
	public static readonly int TRIGGER_GOMELE = Animator.StringToHash("GoMele");

	// Token: 0x040027D4 RID: 10196
	public static readonly int TRIGGER_HANDREADY = Animator.StringToHash("HandReady");

	// Token: 0x040027D5 RID: 10197
	public static readonly int TRIGGER_IDLETIME = Animator.StringToHash("IdleTime");

	// Token: 0x040027D6 RID: 10198
	public static readonly int TRIGGER_LOOK = Animator.StringToHash("Look");

	// Token: 0x040027D7 RID: 10199
	public static readonly int TRIGGER_MAGINFROMINV = Animator.StringToHash("MagInFromInv");

	// Token: 0x040027D8 RID: 10200
	public static readonly int TRIGGER_MAGOUTFROMINV = Animator.StringToHash("MagOutFromInv");

	// Token: 0x040027D9 RID: 10201
	public static readonly int TRIGGER_MAGSWAPEND = Animator.StringToHash("MagSwapEnd");

	// Token: 0x040027DA RID: 10202
	public static readonly int TRIGGER_MODSWITCH = Animator.StringToHash("ModSwitch");

	// Token: 0x040027DB RID: 10203
	public static readonly int TRIGGER_RADIO = Animator.StringToHash("Radio");

	// Token: 0x040027DC RID: 10204
	public static readonly int TRIGGER_RELOAD = Animator.StringToHash("Reload");

	// Token: 0x040027DD RID: 10205
	public static readonly int TRIGGER_RELOADFAST = Animator.StringToHash("ReloadFast");

	// Token: 0x040027DE RID: 10206
	public static readonly int TRIGGER_STOCKSWITCH = Animator.StringToHash("StockSwitch");

	// Token: 0x040027DF RID: 10207
	public static readonly int FLOAT_IS_AIMING = Animator.StringToHash("IsAimingFloat");

	// Token: 0x040027E0 RID: 10208
	public static readonly int FLOAT_PREV_AIMING_STATE = Animator.StringToHash("PrevIsAimingFloatState");

	// Token: 0x040027E1 RID: 10209
	public static readonly int TRIGGER_AIMING_IN = Animator.StringToHash("AimingIn");

	// Token: 0x040027E2 RID: 10210
	public static readonly int TRIGGER_AIMING_OUT = Animator.StringToHash("AimingOut");

	// Token: 0x040027E3 RID: 10211
	public static readonly int BOOL_BIPOD = Animator.StringToHash("Bipod");

	// Token: 0x040027E4 RID: 10212
	public static readonly int BOOL_MOUNTED = Animator.StringToHash("Mounted");
}
