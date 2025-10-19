using System;
using UnityEngine;

// Token: 0x02000D98 RID: 3480
public abstract class GClass1460
{
	// Token: 0x06006ADF RID: 27359 RVA: 0x0042F184 File Offset: 0x0042D384
	public static Transform[] GetBonesOfType(GClass1460.BoneType boneType, Transform[] bones)
	{
		Transform[] array = new Transform[0];
		foreach (Transform transform in bones)
		{
			if (transform != null && GClass1460.GetBoneType(transform.name) == boneType)
			{
				Array.Resize<Transform>(ref array, array.Length + 1);
				array[array.Length - 1] = transform;
			}
		}
		return array;
	}

	// Token: 0x06006AE0 RID: 27360 RVA: 0x0042F1D8 File Offset: 0x0042D3D8
	public static Transform[] GetBonesOfSide(GClass1460.BoneSide boneSide, Transform[] bones)
	{
		Transform[] array = new Transform[0];
		foreach (Transform transform in bones)
		{
			if (transform != null && GClass1460.GetBoneSide(transform.name) == boneSide)
			{
				Array.Resize<Transform>(ref array, array.Length + 1);
				array[array.Length - 1] = transform;
			}
		}
		return array;
	}

	// Token: 0x06006AE1 RID: 27361 RVA: 0x0042F22C File Offset: 0x0042D42C
	public static Transform[] GetBonesOfTypeAndSide(GClass1460.BoneType boneType, GClass1460.BoneSide boneSide, Transform[] bones)
	{
		Transform[] bonesOfType = GClass1460.GetBonesOfType(boneType, bones);
		return GClass1460.GetBonesOfSide(boneSide, bonesOfType);
	}

	// Token: 0x06006AE2 RID: 27362 RVA: 0x0042F248 File Offset: 0x0042D448
	public static Transform GetFirstBoneOfTypeAndSide(GClass1460.BoneType boneType, GClass1460.BoneSide boneSide, Transform[] bones)
	{
		Transform[] bonesOfTypeAndSide = GClass1460.GetBonesOfTypeAndSide(boneType, boneSide, bones);
		if (bonesOfTypeAndSide.Length == 0)
		{
			return null;
		}
		return bonesOfTypeAndSide[0];
	}

	// Token: 0x06006AE3 RID: 27363 RVA: 0x0042F268 File Offset: 0x0042D468
	public static Transform GetNamingMatch(Transform[] transforms, params string[][] namings)
	{
		int i = 0;
		IL_43:
		while (i < transforms.Length)
		{
			Transform transform = transforms[i];
			bool flag = true;
			int j = 0;
			while (j < namings.Length)
			{
				string[] namingConvention = namings[j];
				if (GClass1460.smethod_9(transform.name, namingConvention))
				{
					j++;
				}
				else
				{
					flag = false;
					IL_3C:
					if (!flag)
					{
						i++;
						goto IL_43;
					}
					return transform;
				}
			}
			goto IL_3C;
		}
		return null;
	}

	// Token: 0x06006AE4 RID: 27364 RVA: 0x001BF3FF File Offset: 0x001BD5FF
	public static GClass1460.BoneType GetBoneType(string boneName)
	{
		if (GClass1460.smethod_2(boneName))
		{
			return GClass1460.BoneType.Spine;
		}
		if (GClass1460.smethod_3(boneName))
		{
			return GClass1460.BoneType.Head;
		}
		if (GClass1460.smethod_4(boneName))
		{
			return GClass1460.BoneType.Arm;
		}
		if (GClass1460.smethod_5(boneName))
		{
			return GClass1460.BoneType.Leg;
		}
		if (GClass1460.smethod_6(boneName))
		{
			return GClass1460.BoneType.Tail;
		}
		if (GClass1460.smethod_7(boneName))
		{
			return GClass1460.BoneType.Eye;
		}
		return GClass1460.BoneType.Unassigned;
	}

	// Token: 0x06006AE5 RID: 27365 RVA: 0x001BF43E File Offset: 0x001BD63E
	public static GClass1460.BoneSide GetBoneSide(string boneName)
	{
		if (GClass1460.smethod_0(boneName))
		{
			return GClass1460.BoneSide.Left;
		}
		if (GClass1460.smethod_1(boneName))
		{
			return GClass1460.BoneSide.Right;
		}
		return GClass1460.BoneSide.Center;
	}

	// Token: 0x06006AE6 RID: 27366 RVA: 0x001BF455 File Offset: 0x001BD655
	public static Transform GetBone(Transform[] transforms, GClass1460.BoneType boneType, GClass1460.BoneSide boneSide = GClass1460.BoneSide.Center, params string[][] namings)
	{
		return GClass1460.GetNamingMatch(GClass1460.GetBonesOfTypeAndSide(boneType, boneSide, transforms), namings);
	}

	// Token: 0x06006AE7 RID: 27367 RVA: 0x001BF465 File Offset: 0x001BD665
	public static bool smethod_0(string boneName)
	{
		return GClass1460.smethod_9(boneName, GClass1460.typeLeft) || GClass1460.smethod_14(boneName) == "L" || GClass1460.smethod_13(boneName) == "L";
	}

	// Token: 0x06006AE8 RID: 27368 RVA: 0x001BF498 File Offset: 0x001BD698
	public static bool smethod_1(string boneName)
	{
		return GClass1460.smethod_9(boneName, GClass1460.typeRight) || GClass1460.smethod_14(boneName) == "R" || GClass1460.smethod_13(boneName) == "R";
	}

	// Token: 0x06006AE9 RID: 27369 RVA: 0x001BF4CB File Offset: 0x001BD6CB
	public static bool smethod_2(string boneName)
	{
		return GClass1460.smethod_9(boneName, GClass1460.typeSpine) && !GClass1460.smethod_10(boneName, GClass1460.typeExcludeSpine);
	}

	// Token: 0x06006AEA RID: 27370 RVA: 0x001BF4EA File Offset: 0x001BD6EA
	public static bool smethod_3(string boneName)
	{
		return GClass1460.smethod_9(boneName, GClass1460.typeHead) && !GClass1460.smethod_10(boneName, GClass1460.typeExcludeHead);
	}

	// Token: 0x06006AEB RID: 27371 RVA: 0x001BF509 File Offset: 0x001BD709
	public static bool smethod_4(string boneName)
	{
		return GClass1460.smethod_9(boneName, GClass1460.typeArm) && !GClass1460.smethod_10(boneName, GClass1460.typeExcludeArm);
	}

	// Token: 0x06006AEC RID: 27372 RVA: 0x001BF528 File Offset: 0x001BD728
	public static bool smethod_5(string boneName)
	{
		return GClass1460.smethod_9(boneName, GClass1460.typeLeg) && !GClass1460.smethod_10(boneName, GClass1460.typeExcludeLeg);
	}

	// Token: 0x06006AED RID: 27373 RVA: 0x001BF547 File Offset: 0x001BD747
	public static bool smethod_6(string boneName)
	{
		return GClass1460.smethod_9(boneName, GClass1460.typeTail) && !GClass1460.smethod_10(boneName, GClass1460.typeExcludeTail);
	}

	// Token: 0x06006AEE RID: 27374 RVA: 0x001BF566 File Offset: 0x001BD766
	public static bool smethod_7(string boneName)
	{
		return GClass1460.smethod_9(boneName, GClass1460.typeEye) && !GClass1460.smethod_10(boneName, GClass1460.typeExcludeEye);
	}

	// Token: 0x06006AEF RID: 27375 RVA: 0x001BF585 File Offset: 0x001BD785
	public static bool smethod_8(string boneName)
	{
		return GClass1460.smethod_9(boneName, GClass1460.typeExclude);
	}

	// Token: 0x06006AF0 RID: 27376 RVA: 0x0042F2C4 File Offset: 0x0042D4C4
	public static bool smethod_9(string boneName, string[] namingConvention)
	{
		if (GClass1460.smethod_10(boneName, GClass1460.typeExclude))
		{
			return false;
		}
		foreach (string value in namingConvention)
		{
			if (boneName.Contains(value))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06006AF1 RID: 27377 RVA: 0x0042F300 File Offset: 0x0042D500
	public static bool smethod_10(string boneName, string[] namingConvention)
	{
		foreach (string value in namingConvention)
		{
			if (boneName.Contains(value))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06006AF2 RID: 27378 RVA: 0x0042F330 File Offset: 0x0042D530
	public static bool smethod_11(string boneName, string[] namingConvention)
	{
		foreach (string letter in namingConvention)
		{
			if (GClass1460.smethod_12(boneName, letter))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06006AF3 RID: 27379 RVA: 0x001BF592 File Offset: 0x001BD792
	public static bool smethod_12(string boneName, string letter)
	{
		return boneName.Substring(boneName.Length - 1, 1) == letter;
	}

	// Token: 0x06006AF4 RID: 27380 RVA: 0x001BF5A9 File Offset: 0x001BD7A9
	public static string smethod_13(string boneName)
	{
		if (boneName.Length > 0)
		{
			return boneName.Substring(0, 1);
		}
		return "";
	}

	// Token: 0x06006AF5 RID: 27381 RVA: 0x001BF5C2 File Offset: 0x001BD7C2
	public static string smethod_14(string boneName)
	{
		if (boneName.Length > 0)
		{
			return boneName.Substring(boneName.Length - 1, 1);
		}
		return "";
	}

	// Token: 0x04005DC8 RID: 24008
	public static string[] typeLeft = new string[]
	{
		" L ",
		"_L_",
		"-L-",
		" l ",
		"_l_",
		"-l-",
		"Left",
		"left",
		"CATRigL"
	};

	// Token: 0x04005DC9 RID: 24009
	public static string[] typeRight = new string[]
	{
		" R ",
		"_R_",
		"-R-",
		" r ",
		"_r_",
		"-r-",
		"Right",
		"right",
		"CATRigR"
	};

	// Token: 0x04005DCA RID: 24010
	public static string[] typeSpine = new string[]
	{
		"Spine",
		"spine",
		"Pelvis",
		"pelvis",
		"Root",
		"root",
		"Torso",
		"torso",
		"Body",
		"body",
		"Hips",
		"hips",
		"Neck",
		"neck",
		"Chest",
		"chest"
	};

	// Token: 0x04005DCB RID: 24011
	public static string[] typeHead = new string[]
	{
		"Head",
		"head"
	};

	// Token: 0x04005DCC RID: 24012
	public static string[] typeArm = new string[]
	{
		"Arm",
		"arm",
		"Hand",
		"hand",
		"Wrist",
		"Wrist",
		"Elbow",
		"elbow",
		"Palm",
		"palm"
	};

	// Token: 0x04005DCD RID: 24013
	public static string[] typeLeg = new string[]
	{
		"Leg",
		"leg",
		"Thigh",
		"thigh",
		"Calf",
		"calf",
		"Femur",
		"femur",
		"Knee",
		"knee",
		"Foot",
		"foot",
		"Ankle",
		"ankle",
		"Hip",
		"hip"
	};

	// Token: 0x04005DCE RID: 24014
	public static string[] typeTail = new string[]
	{
		"Tail",
		"tail"
	};

	// Token: 0x04005DCF RID: 24015
	public static string[] typeEye = new string[]
	{
		"Eye",
		"eye"
	};

	// Token: 0x04005DD0 RID: 24016
	public static string[] typeExclude = new string[]
	{
		"Nub",
		"Dummy",
		"dummy",
		"Tip",
		"IK",
		"Mesh"
	};

	// Token: 0x04005DD1 RID: 24017
	public static string[] typeExcludeSpine = new string[]
	{
		"Head",
		"head"
	};

	// Token: 0x04005DD2 RID: 24018
	public static string[] typeExcludeHead = new string[]
	{
		"Top",
		"End"
	};

	// Token: 0x04005DD3 RID: 24019
	public static string[] typeExcludeArm = new string[]
	{
		"Collar",
		"collar",
		"Clavicle",
		"clavicle",
		"Finger",
		"finger",
		"Index",
		"index",
		"Mid",
		"mid",
		"Pinky",
		"pinky",
		"Ring",
		"Thumb",
		"thumb",
		"Adjust",
		"adjust",
		"Twist",
		"twist"
	};

	// Token: 0x04005DD4 RID: 24020
	public static string[] typeExcludeLeg = new string[]
	{
		"Toe",
		"toe",
		"Platform",
		"Adjust",
		"adjust",
		"Twist",
		"twist"
	};

	// Token: 0x04005DD5 RID: 24021
	public static string[] typeExcludeTail = new string[0];

	// Token: 0x04005DD6 RID: 24022
	public static string[] typeExcludeEye = new string[]
	{
		"Lid",
		"lid",
		"Brow",
		"brow",
		"Lash",
		"lash"
	};

	// Token: 0x04005DD7 RID: 24023
	public static string[] pelvis = new string[]
	{
		"Pelvis",
		"pelvis",
		"Hip",
		"hip"
	};

	// Token: 0x04005DD8 RID: 24024
	public static string[] hand = new string[]
	{
		"Hand",
		"hand",
		"Wrist",
		"wrist",
		"Palm",
		"palm"
	};

	// Token: 0x04005DD9 RID: 24025
	public static string[] foot = new string[]
	{
		"Foot",
		"foot",
		"Ankle",
		"ankle"
	};

	// Token: 0x02002799 RID: 10137
	[Serializable]
	public enum BoneType
	{
		// Token: 0x0400E5C5 RID: 58821
		Unassigned,
		// Token: 0x0400E5C6 RID: 58822
		Spine,
		// Token: 0x0400E5C7 RID: 58823
		Head,
		// Token: 0x0400E5C8 RID: 58824
		Arm,
		// Token: 0x0400E5C9 RID: 58825
		Leg,
		// Token: 0x0400E5CA RID: 58826
		Tail,
		// Token: 0x0400E5CB RID: 58827
		Eye
	}

	// Token: 0x0200279A RID: 10138
	[Serializable]
	public enum BoneSide
	{
		// Token: 0x0400E5CD RID: 58829
		Center,
		// Token: 0x0400E5CE RID: 58830
		Left,
		// Token: 0x0400E5CF RID: 58831
		Right
	}
}
