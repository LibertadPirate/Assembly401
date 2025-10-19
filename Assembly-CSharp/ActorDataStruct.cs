using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BitPacking;
using Comfort.Common;
using EFT;
using EFT.HealthSystem;
using UnityEngine;

// Token: 0x020001EF RID: 495
public struct ActorDataStruct
{
	// Token: 0x170002AA RID: 682
	// (get) Token: 0x06000B33 RID: 2867 RVA: 0x0017D0DF File Offset: 0x0017B2DF
	public bool InitedBotData
	{
		get
		{
			return this.BotData.Inited;
		}
	}

	// Token: 0x170002AB RID: 683
	// (get) Token: 0x06000B34 RID: 2868 RVA: 0x0017D0EC File Offset: 0x0017B2EC
	public string Name
	{
		get
		{
			return this.BotData.Name;
		}
	}

	// Token: 0x170002AC RID: 684
	// (get) Token: 0x06000B35 RID: 2869 RVA: 0x0017D0F9 File Offset: 0x0017B2F9
	public EBotState Status
	{
		get
		{
			return this.BotData.Status;
		}
	}

	// Token: 0x170002AD RID: 685
	// (get) Token: 0x06000B36 RID: 2870 RVA: 0x0017D106 File Offset: 0x0017B306
	public int MainTactic
	{
		get
		{
			return this.BotData.MainTactic;
		}
	}

	// Token: 0x170002AE RID: 686
	// (get) Token: 0x06000B37 RID: 2871 RVA: 0x0017D113 File Offset: 0x0017B313
	public string StrategyName
	{
		get
		{
			return this.BotData.StrategyName;
		}
	}

	// Token: 0x170002AF RID: 687
	// (get) Token: 0x06000B38 RID: 2872 RVA: 0x0017D120 File Offset: 0x0017B320
	public int Ammo
	{
		get
		{
			return this.BotData.Ammo;
		}
	}

	// Token: 0x170002B0 RID: 688
	// (get) Token: 0x06000B39 RID: 2873 RVA: 0x0017D12D File Offset: 0x0017B32D
	public string LookDirType
	{
		get
		{
			return this.BotData.LookDirType;
		}
	}

	// Token: 0x170002B1 RID: 689
	// (get) Token: 0x06000B3A RID: 2874 RVA: 0x0017D13A File Offset: 0x0017B33A
	public string Target
	{
		get
		{
			return this.BotData.Target;
		}
	}

	// Token: 0x170002B2 RID: 690
	// (get) Token: 0x06000B3B RID: 2875 RVA: 0x0017D147 File Offset: 0x0017B347
	public float VisibleDist
	{
		get
		{
			return this.BotData.VisibleDist;
		}
	}

	// Token: 0x170002B3 RID: 691
	// (get) Token: 0x06000B3C RID: 2876 RVA: 0x0017D154 File Offset: 0x0017B354
	public float GreenDist
	{
		get
		{
			return this.BotData.GreenDist;
		}
	}

	// Token: 0x170002B4 RID: 692
	// (get) Token: 0x06000B3D RID: 2877 RVA: 0x0017D161 File Offset: 0x0017B361
	public int HourServer
	{
		get
		{
			return this.BotData.HourServer;
		}
	}

	// Token: 0x170002B5 RID: 693
	// (get) Token: 0x06000B3E RID: 2878 RVA: 0x0017D16E File Offset: 0x0017B36E
	public bool InCover
	{
		get
		{
			return this.BotData.InCover;
		}
	}

	// Token: 0x170002B6 RID: 694
	// (get) Token: 0x06000B3F RID: 2879 RVA: 0x0017D17B File Offset: 0x0017B37B
	public byte GreenType
	{
		get
		{
			return this.BotData.GreenType;
		}
	}

	// Token: 0x170002B7 RID: 695
	// (get) Token: 0x06000B40 RID: 2880 RVA: 0x0017D188 File Offset: 0x0017B388
	public int CoverIndex
	{
		get
		{
			return this.BotData.CoverIndex;
		}
	}

	// Token: 0x170002B8 RID: 696
	// (get) Token: 0x06000B41 RID: 2881 RVA: 0x0017D195 File Offset: 0x0017B395
	public bool UnderFire
	{
		get
		{
			return this.BotData.UnderFire;
		}
	}

	// Token: 0x170002B9 RID: 697
	// (get) Token: 0x06000B42 RID: 2882 RVA: 0x0017D1A2 File Offset: 0x0017B3A2
	public bool TriangleLoad
	{
		get
		{
			return this.BotData.TriangleLoad;
		}
	}

	// Token: 0x170002BA RID: 698
	// (get) Token: 0x06000B43 RID: 2883 RVA: 0x0017D1AF File Offset: 0x0017B3AF
	public bool IsInSpawnWeapon
	{
		get
		{
			return this.BotData.IsInSpawnWeapon;
		}
	}

	// Token: 0x170002BB RID: 699
	// (get) Token: 0x06000B44 RID: 2884 RVA: 0x0017D1BC File Offset: 0x0017B3BC
	public bool Reloading
	{
		get
		{
			return this.BotData.Reloading;
		}
	}

	// Token: 0x170002BC RID: 700
	// (get) Token: 0x06000B45 RID: 2885 RVA: 0x0017D1C9 File Offset: 0x0017B3C9
	public bool HaveAxeEnemy
	{
		get
		{
			return this.BotData.HaveAxeEnemy;
		}
	}

	// Token: 0x170002BD RID: 701
	// (get) Token: 0x06000B46 RID: 2886 RVA: 0x0017D1D6 File Offset: 0x0017B3D6
	public bool IsProblem
	{
		get
		{
			return this.BotData.IsProblem;
		}
	}

	// Token: 0x170002BE RID: 702
	// (get) Token: 0x06000B47 RID: 2887 RVA: 0x0017D1E3 File Offset: 0x0017B3E3
	public int Request
	{
		get
		{
			return this.BotData.Request;
		}
	}

	// Token: 0x170002BF RID: 703
	// (get) Token: 0x06000B48 RID: 2888 RVA: 0x0017D1F0 File Offset: 0x0017B3F0
	public int HealthHead
	{
		get
		{
			return this.HeathsData.HealthHead;
		}
	}

	// Token: 0x170002C0 RID: 704
	// (get) Token: 0x06000B49 RID: 2889 RVA: 0x0017D1FD File Offset: 0x0017B3FD
	public int HealthBody
	{
		get
		{
			return this.HeathsData.HealthBody;
		}
	}

	// Token: 0x170002C1 RID: 705
	// (get) Token: 0x06000B4A RID: 2890 RVA: 0x0017D20A File Offset: 0x0017B40A
	public int HealthStomach
	{
		get
		{
			return this.HeathsData.HealthStomach;
		}
	}

	// Token: 0x170002C2 RID: 706
	// (get) Token: 0x06000B4B RID: 2891 RVA: 0x0017D217 File Offset: 0x0017B417
	public int HealthLeftArm
	{
		get
		{
			return this.HeathsData.HealthLeftArm;
		}
	}

	// Token: 0x170002C3 RID: 707
	// (get) Token: 0x06000B4C RID: 2892 RVA: 0x0017D224 File Offset: 0x0017B424
	public int HealthRightArm
	{
		get
		{
			return this.HeathsData.HealthRightArm;
		}
	}

	// Token: 0x170002C4 RID: 708
	// (get) Token: 0x06000B4D RID: 2893 RVA: 0x0017D231 File Offset: 0x0017B431
	public int HealthLeftLeg
	{
		get
		{
			return this.HeathsData.HealthLeftLeg;
		}
	}

	// Token: 0x170002C5 RID: 709
	// (get) Token: 0x06000B4E RID: 2894 RVA: 0x0017D23E File Offset: 0x0017B43E
	public int HealthRightLeg
	{
		get
		{
			return this.HeathsData.HealthRightLeg;
		}
	}

	// Token: 0x170002C6 RID: 710
	// (get) Token: 0x06000B4F RID: 2895 RVA: 0x0017D24B File Offset: 0x0017B44B
	public int MaxHealthHead
	{
		get
		{
			return this.HeathsData.MaxHealthHead;
		}
	}

	// Token: 0x170002C7 RID: 711
	// (get) Token: 0x06000B50 RID: 2896 RVA: 0x0017D258 File Offset: 0x0017B458
	public int MaxHealthBody
	{
		get
		{
			return this.HeathsData.MaxHealthBody;
		}
	}

	// Token: 0x170002C8 RID: 712
	// (get) Token: 0x06000B51 RID: 2897 RVA: 0x0017D265 File Offset: 0x0017B465
	public int MaxHealthStomach
	{
		get
		{
			return this.HeathsData.MaxHealthStomach;
		}
	}

	// Token: 0x170002C9 RID: 713
	// (get) Token: 0x06000B52 RID: 2898 RVA: 0x0017D272 File Offset: 0x0017B472
	public int MaxHealthLeftArm
	{
		get
		{
			return this.HeathsData.MaxHealthLeftArm;
		}
	}

	// Token: 0x170002CA RID: 714
	// (get) Token: 0x06000B53 RID: 2899 RVA: 0x0017D27F File Offset: 0x0017B47F
	public int MaxHealthRightArm
	{
		get
		{
			return this.HeathsData.MaxHealthRightArm;
		}
	}

	// Token: 0x170002CB RID: 715
	// (get) Token: 0x06000B54 RID: 2900 RVA: 0x0017D28C File Offset: 0x0017B48C
	public int MaxHealthLeftLeg
	{
		get
		{
			return this.HeathsData.MaxHealthLeftLeg;
		}
	}

	// Token: 0x170002CC RID: 716
	// (get) Token: 0x06000B55 RID: 2901 RVA: 0x0017D299 File Offset: 0x0017B499
	public int MaxHealthRightLeg
	{
		get
		{
			return this.HeathsData.MaxHealthRightLeg;
		}
	}

	// Token: 0x170002CD RID: 717
	// (get) Token: 0x06000B56 RID: 2902 RVA: 0x0017D2A6 File Offset: 0x0017B4A6
	public bool HealthHeadBL
	{
		get
		{
			return this.HeathsData.HealthHeadBL;
		}
	}

	// Token: 0x170002CE RID: 718
	// (get) Token: 0x06000B57 RID: 2903 RVA: 0x0017D2B3 File Offset: 0x0017B4B3
	public bool HealthBodyBL
	{
		get
		{
			return this.HeathsData.HealthBodyBL;
		}
	}

	// Token: 0x170002CF RID: 719
	// (get) Token: 0x06000B58 RID: 2904 RVA: 0x0017D2C0 File Offset: 0x0017B4C0
	public bool HealthStomachBL
	{
		get
		{
			return this.HeathsData.HealthStomachBL;
		}
	}

	// Token: 0x170002D0 RID: 720
	// (get) Token: 0x06000B59 RID: 2905 RVA: 0x0017D2CD File Offset: 0x0017B4CD
	public bool HealthLeftArmBL
	{
		get
		{
			return this.HeathsData.HealthLeftArmBL;
		}
	}

	// Token: 0x170002D1 RID: 721
	// (get) Token: 0x06000B5A RID: 2906 RVA: 0x0017D2DA File Offset: 0x0017B4DA
	public bool HealthRightArmBL
	{
		get
		{
			return this.HeathsData.HealthRightArmBL;
		}
	}

	// Token: 0x170002D2 RID: 722
	// (get) Token: 0x06000B5B RID: 2907 RVA: 0x0017D2E7 File Offset: 0x0017B4E7
	public bool HealthLeftLegBL
	{
		get
		{
			return this.HeathsData.HealthLeftLegBL;
		}
	}

	// Token: 0x170002D3 RID: 723
	// (get) Token: 0x06000B5C RID: 2908 RVA: 0x0017D2F4 File Offset: 0x0017B4F4
	public bool HealthRightLegBL
	{
		get
		{
			return this.HeathsData.HealthRightLegBL;
		}
	}

	// Token: 0x170002D4 RID: 724
	// (get) Token: 0x06000B5D RID: 2909 RVA: 0x0017D301 File Offset: 0x0017B501
	public bool HealthRightLegBroken
	{
		get
		{
			return this.HeathsData.HealthRightLegBroken;
		}
	}

	// Token: 0x170002D5 RID: 725
	// (get) Token: 0x06000B5E RID: 2910 RVA: 0x0017D30E File Offset: 0x0017B50E
	public bool HealthHeadBroken
	{
		get
		{
			return this.HeathsData.HealthHeadBroken;
		}
	}

	// Token: 0x170002D6 RID: 726
	// (get) Token: 0x06000B5F RID: 2911 RVA: 0x0017D31B File Offset: 0x0017B51B
	public bool HealthBodyBroken
	{
		get
		{
			return this.HeathsData.HealthBodyBroken;
		}
	}

	// Token: 0x170002D7 RID: 727
	// (get) Token: 0x06000B60 RID: 2912 RVA: 0x0017D328 File Offset: 0x0017B528
	public bool HealthStomachBroken
	{
		get
		{
			return this.HeathsData.HealthStomachBroken;
		}
	}

	// Token: 0x170002D8 RID: 728
	// (get) Token: 0x06000B61 RID: 2913 RVA: 0x0017D335 File Offset: 0x0017B535
	public bool HealthLeftArmBroken
	{
		get
		{
			return this.HeathsData.HealthLeftArmBroken;
		}
	}

	// Token: 0x170002D9 RID: 729
	// (get) Token: 0x06000B62 RID: 2914 RVA: 0x0017D342 File Offset: 0x0017B542
	public bool HealthRightArmBroken
	{
		get
		{
			return this.HeathsData.HealthRightArmBroken;
		}
	}

	// Token: 0x170002DA RID: 730
	// (get) Token: 0x06000B63 RID: 2915 RVA: 0x0017D34F File Offset: 0x0017B54F
	public bool HealthLeftLegBroken
	{
		get
		{
			return this.HeathsData.HealthLeftLegBroken;
		}
	}

	// Token: 0x170002DB RID: 731
	// (get) Token: 0x06000B64 RID: 2916 RVA: 0x0017D35C File Offset: 0x0017B55C
	public bool Shooting
	{
		get
		{
			return this.BotData.Shooting;
		}
	}

	// Token: 0x170002DC RID: 732
	// (get) Token: 0x06000B65 RID: 2917 RVA: 0x0017D369 File Offset: 0x0017B569
	public bool HaveGrenade
	{
		get
		{
			return this.BotData.HaveGrenade;
		}
	}

	// Token: 0x170002DD RID: 733
	// (get) Token: 0x06000B66 RID: 2918 RVA: 0x0017D376 File Offset: 0x0017B576
	public bool HaveUnderbarrelLauncher
	{
		get
		{
			return this.BotData.HaveUnderbarrelLauncher;
		}
	}

	// Token: 0x170002DE RID: 734
	// (get) Token: 0x06000B67 RID: 2919 RVA: 0x0017D383 File Offset: 0x0017B583
	public bool UnderbarrelLauncherActive
	{
		get
		{
			return this.BotData.UnderbarrelLauncherActive;
		}
	}

	// Token: 0x170002DF RID: 735
	// (get) Token: 0x06000B68 RID: 2920 RVA: 0x0017D390 File Offset: 0x0017B590
	public bool UnderbarrelLauncherHasAmmoInChamber
	{
		get
		{
			return this.BotData.UnderbarrelLauncherHasAmmoInChamber;
		}
	}

	// Token: 0x170002E0 RID: 736
	// (get) Token: 0x06000B69 RID: 2921 RVA: 0x0017D39D File Offset: 0x0017B59D
	public bool IsFlashed
	{
		get
		{
			return this.BotData.IsFlashed;
		}
	}

	// Token: 0x170002E1 RID: 737
	// (get) Token: 0x06000B6A RID: 2922 RVA: 0x0017D3AA File Offset: 0x0017B5AA
	public bool IsParametesChanged
	{
		get
		{
			return this.BotData.IsParametesChanged;
		}
	}

	// Token: 0x170002E2 RID: 738
	// (get) Token: 0x06000B6B RID: 2923 RVA: 0x0017D3B7 File Offset: 0x0017B5B7
	public bool IsLay
	{
		get
		{
			return this.BotData.IsLay;
		}
	}

	// Token: 0x170002E3 RID: 739
	// (get) Token: 0x06000B6C RID: 2924 RVA: 0x0017D3C4 File Offset: 0x0017B5C4
	public bool IsInPronePos
	{
		get
		{
			return this.BotData.IsInPronePos;
		}
	}

	// Token: 0x170002E4 RID: 740
	// (get) Token: 0x06000B6D RID: 2925 RVA: 0x0017D3D1 File Offset: 0x0017B5D1
	public float PoseLevel
	{
		get
		{
			return this.BotData.PoseLevel;
		}
	}

	// Token: 0x170002E5 RID: 741
	// (get) Token: 0x06000B6E RID: 2926 RVA: 0x0017D3DE File Offset: 0x0017B5DE
	public bool IsGoalEnemyVisible
	{
		get
		{
			return this.BotData.IsGoalEnemyVisible;
		}
	}

	// Token: 0x170002E6 RID: 742
	// (get) Token: 0x06000B6F RID: 2927 RVA: 0x0017D3EB File Offset: 0x0017B5EB
	public float BaseVisibilityChangeSpeed
	{
		get
		{
			return this.BotData.BaseVisibilityChangeSpeed;
		}
	}

	// Token: 0x170002E7 RID: 743
	// (get) Token: 0x06000B70 RID: 2928 RVA: 0x0017D3F8 File Offset: 0x0017B5F8
	public float AccuratySpeed
	{
		get
		{
			return this.BotData.AccuratySpeed;
		}
	}

	// Token: 0x170002E8 RID: 744
	// (get) Token: 0x06000B71 RID: 2929 RVA: 0x0017D405 File Offset: 0x0017B605
	public float ScatteringPerMeter
	{
		get
		{
			return this.BotData.ScatteringPerMeter;
		}
	}

	// Token: 0x170002E9 RID: 745
	// (get) Token: 0x06000B72 RID: 2930 RVA: 0x0017D412 File Offset: 0x0017B612
	public float RuntimeVisionEffectK
	{
		get
		{
			return this.BotData.RuntimeVisionEffectK;
		}
	}

	// Token: 0x170002EA RID: 746
	// (get) Token: 0x06000B73 RID: 2931 RVA: 0x0017D41F File Offset: 0x0017B61F
	public float RuntimeVisionEffectKCur
	{
		get
		{
			return this.BotData.RuntimeVisionEffectKCur;
		}
	}

	// Token: 0x170002EB RID: 747
	// (get) Token: 0x06000B74 RID: 2932 RVA: 0x0017D42C File Offset: 0x0017B62C
	public float ScatteringPerMeterCur
	{
		get
		{
			return this.BotData.ScatteringPerMeterCur;
		}
	}

	// Token: 0x170002EC RID: 748
	// (get) Token: 0x06000B75 RID: 2933 RVA: 0x0017D439 File Offset: 0x0017B639
	public bool ShallRunIfNoAmmo
	{
		get
		{
			return this.BotData.ShallRunIfNoAmmo;
		}
	}

	// Token: 0x170002ED RID: 749
	// (get) Token: 0x06000B76 RID: 2934 RVA: 0x0017D446 File Offset: 0x0017B646
	public string LayerName
	{
		get
		{
			return this.BotData.LayerName;
		}
	}

	// Token: 0x170002EE RID: 750
	// (get) Token: 0x06000B77 RID: 2935 RVA: 0x0017D453 File Offset: 0x0017B653
	public string NodeName
	{
		get
		{
			return this.BotData.NodeName;
		}
	}

	// Token: 0x170002EF RID: 751
	// (get) Token: 0x06000B78 RID: 2936 RVA: 0x0017D460 File Offset: 0x0017B660
	public int NodeRepeats
	{
		get
		{
			return this.BotData.NodeRepeats;
		}
	}

	// Token: 0x170002F0 RID: 752
	// (get) Token: 0x06000B79 RID: 2937 RVA: 0x0017D46D File Offset: 0x0017B66D
	public string PrevNodeName
	{
		get
		{
			return this.BotData.PrevNodeName;
		}
	}

	// Token: 0x170002F1 RID: 753
	// (get) Token: 0x06000B7A RID: 2938 RVA: 0x0017D47A File Offset: 0x0017B67A
	public string Reason
	{
		get
		{
			return this.BotData.Reason;
		}
	}

	// Token: 0x170002F2 RID: 754
	// (get) Token: 0x06000B7B RID: 2939 RVA: 0x0017D487 File Offset: 0x0017B687
	public string PrevNodeExitReason
	{
		get
		{
			return this.BotData.PrevNodeExitReason;
		}
	}

	// Token: 0x170002F3 RID: 755
	// (get) Token: 0x06000B7C RID: 2940 RVA: 0x0017D494 File Offset: 0x0017B694
	public string CustomData
	{
		get
		{
			return this.BotData.CustomData;
		}
	}

	// Token: 0x170002F4 RID: 756
	// (get) Token: 0x06000B7D RID: 2941 RVA: 0x0017D4A1 File Offset: 0x0017B6A1
	public int BotRole
	{
		get
		{
			return this.BotData.BotRole;
		}
	}

	// Token: 0x170002F5 RID: 757
	// (get) Token: 0x06000B7E RID: 2942 RVA: 0x0017D4AE File Offset: 0x0017B6AE
	public int BotDifficulty
	{
		get
		{
			return this.BotData.BotDifficulty;
		}
	}

	// Token: 0x170002F6 RID: 758
	// (get) Token: 0x06000B7F RID: 2943 RVA: 0x0017D4BB File Offset: 0x0017B6BB
	public BotStandByType StandBy
	{
		get
		{
			return this.BotData.StandBy;
		}
	}

	// Token: 0x170002F7 RID: 759
	// (get) Token: 0x06000B80 RID: 2944 RVA: 0x0017D4C8 File Offset: 0x0017B6C8
	public bool UseMeds
	{
		get
		{
			return this.BotData.UseMeds;
		}
	}

	// Token: 0x170002F8 RID: 760
	// (get) Token: 0x06000B81 RID: 2945 RVA: 0x0017D4D5 File Offset: 0x0017B6D5
	public bool HaveMeds
	{
		get
		{
			return this.BotData.HaveMeds;
		}
	}

	// Token: 0x170002F9 RID: 761
	// (get) Token: 0x06000B82 RID: 2946 RVA: 0x0017D4E2 File Offset: 0x0017B6E2
	public bool Damaged
	{
		get
		{
			return this.BotData.Damaged;
		}
	}

	// Token: 0x170002FA RID: 762
	// (get) Token: 0x06000B83 RID: 2947 RVA: 0x0017D4EF File Offset: 0x0017B6EF
	public bool HaveStimulator
	{
		get
		{
			return this.BotData.HaveStimulator;
		}
	}

	// Token: 0x170002FB RID: 763
	// (get) Token: 0x06000B84 RID: 2948 RVA: 0x0017D4FC File Offset: 0x0017B6FC
	public bool UseStimulator
	{
		get
		{
			return this.BotData.UseStimulator;
		}
	}

	// Token: 0x170002FC RID: 764
	// (get) Token: 0x06000B85 RID: 2949 RVA: 0x0017D509 File Offset: 0x0017B709
	public bool HaveSurgical
	{
		get
		{
			return this.BotData.HaveSurgical;
		}
	}

	// Token: 0x170002FD RID: 765
	// (get) Token: 0x06000B86 RID: 2950 RVA: 0x0017D516 File Offset: 0x0017B716
	public bool UseSurgical
	{
		get
		{
			return this.BotData.UseSurgical;
		}
	}

	// Token: 0x170002FE RID: 766
	// (get) Token: 0x06000B87 RID: 2951 RVA: 0x0017D523 File Offset: 0x0017B723
	public int HitsOnMe
	{
		get
		{
			return this.BotData.HitsOnMe;
		}
	}

	// Token: 0x170002FF RID: 767
	// (get) Token: 0x06000B88 RID: 2952 RVA: 0x0017D530 File Offset: 0x0017B730
	public int ShootsOnMe
	{
		get
		{
			return this.BotData.ShootsOnMe;
		}
	}

	// Token: 0x17000300 RID: 768
	// (get) Token: 0x06000B89 RID: 2953 RVA: 0x0017D53D File Offset: 0x0017B73D
	public int Id
	{
		get
		{
			return this.BotData.Id;
		}
	}

	// Token: 0x17000301 RID: 769
	// (get) Token: 0x06000B8A RID: 2954 RVA: 0x0017D54A File Offset: 0x0017B74A
	public bool PatrolPointStatus
	{
		get
		{
			return this.BotData.PatrolPointStatus;
		}
	}

	// Token: 0x17000302 RID: 770
	// (get) Token: 0x06000B8B RID: 2955 RVA: 0x0017D557 File Offset: 0x0017B757
	public bool PatrolWayStatus
	{
		get
		{
			return this.BotData.PatrolWayStatus;
		}
	}

	// Token: 0x17000303 RID: 771
	// (get) Token: 0x06000B8C RID: 2956 RVA: 0x0017D564 File Offset: 0x0017B764
	public Vector3 TargetPoint
	{
		get
		{
			return this.BotData.TargetPoint;
		}
	}

	// Token: 0x17000304 RID: 772
	// (get) Token: 0x06000B8D RID: 2957 RVA: 0x0017D571 File Offset: 0x0017B771
	public Vector3 PositionOnWay
	{
		get
		{
			return this.BotData.PositionOnWay;
		}
	}

	// Token: 0x17000305 RID: 773
	// (get) Token: 0x06000B8E RID: 2958 RVA: 0x0017D57E File Offset: 0x0017B77E
	public int WayPointsCount
	{
		get
		{
			return this.BotData.WayPoints.Length;
		}
	}

	// Token: 0x17000306 RID: 774
	// (get) Token: 0x06000B8F RID: 2959 RVA: 0x0017D58D File Offset: 0x0017B78D
	public Vector3[] WayPoints
	{
		get
		{
			return this.BotData.WayPoints;
		}
	}

	// Token: 0x17000307 RID: 775
	// (get) Token: 0x06000B90 RID: 2960 RVA: 0x0017D59A File Offset: 0x0017B79A
	public int BotMoverCurrentState
	{
		get
		{
			return this.BotData.BotMoverCurrentState;
		}
	}

	// Token: 0x17000308 RID: 776
	// (get) Token: 0x06000B91 RID: 2961 RVA: 0x0017D5A7 File Offset: 0x0017B7A7
	public Vector3 DoorOpenerCurrentDoorPosition
	{
		get
		{
			return this.BotData.DoorOpenerCurrentDoorPosition;
		}
	}

	// Token: 0x17000309 RID: 777
	// (get) Token: 0x06000B92 RID: 2962 RVA: 0x0017D5B4 File Offset: 0x0017B7B4
	public string ProfileId
	{
		get
		{
			IPlayerOwner playerOwner = this.PlayerOwner;
			if (playerOwner == null)
			{
				return null;
			}
			return playerOwner.iPlayer.ProfileId;
		}
	}

	// Token: 0x1700030A RID: 778
	// (get) Token: 0x06000B93 RID: 2963 RVA: 0x0017D5CC File Offset: 0x0017B7CC
	public bool AnyInited
	{
		get
		{
			return this.BotData.Inited || this.AIData.Inited || this.HeathsData.Inited;
		}
	}

	// Token: 0x1700030B RID: 779
	// (get) Token: 0x06000B94 RID: 2964 RVA: 0x0017D5F5 File Offset: 0x0017B7F5
	public EPlayerState PlayerState
	{
		get
		{
			return this.BotData.PlayerState;
		}
	}

	// Token: 0x1700030C RID: 780
	// (get) Token: 0x06000B95 RID: 2965 RVA: 0x0017D602 File Offset: 0x0017B802
	// (set) Token: 0x06000B96 RID: 2966 RVA: 0x0017D60A File Offset: 0x0017B80A
	public bool IsLeavedOrDead { readonly get; set; }

	// Token: 0x06000B97 RID: 2967 RVA: 0x0017D613 File Offset: 0x0017B813
	public static void Serialize(ref ActorDataStruct data, ISerializer stream)
	{
		ActorDataStruct.smethod_3(ref data, stream);
		ActorDataStruct.smethod_4(ref data, stream);
		ActorDataStruct.smethod_1(ref data, stream);
		ActorDataStruct.smethod_2(ref data, stream);
		ActorDataStruct.smethod_0(ref data, stream);
	}

	// Token: 0x06000B98 RID: 2968 RVA: 0x00293BEC File Offset: 0x00291DEC
	public static void smethod_0(ref ActorDataStruct data, ISerializer stream)
	{
		string profileID = (data.PlayerOwner != null) ? data.ProfileId : "no id";
		stream.SerializeLimitedString(ref profileID, ' ', 'z', BitPackingTag.DebugBotStructProfileId, new uint?(1600U));
		if (stream.StreamMode == EBitStreamMode.Reading)
		{
			GameWorld instance = Singleton<GameWorld>.Instance;
			if (instance != null)
			{
				ActorDataStruct.Class131 @class = new ActorDataStruct.Class131();
				@class.player = instance.GetAlivePlayerBridgeByProfileID(profileID);
				if (@class.player == null)
				{
					return;
				}
				data.PlayerOwner = @class.player;
				@class.cache = data;
				@class.player.iPlayer.OnIPlayerDeadOrUnspawn += @class.method_0;
			}
		}
	}

	// Token: 0x06000B99 RID: 2969 RVA: 0x00293C94 File Offset: 0x00291E94
	public static void smethod_1(ref ActorDataStruct data, ISerializer stream)
	{
		stream.Serialize(ref data.AIData.Inited);
		stream.Serialize(ref data.AIData.PowerOfEquipment);
		stream.Serialize(ref data.AIData.PlaceInfoId);
		stream.Serialize(ref data.AIData.IsInTree);
		stream.Serialize(ref data.AIData.Nickname, new uint?(1600U));
		stream.Serialize(ref data.AIData.IsAggressor);
		stream.Serialize(ref data.AIData.BossNoAttack);
		stream.Serialize(ref data.AIData.ScavAttacker);
		stream.Serialize(ref data.AIData.CanBeFreeKilled);
		stream.Serialize(ref data.AIData.IsPursuitable);
		stream.Serialize(ref data.AIData.IsAxe);
		stream.SerializeLimitedString(ref data.AIData.shotNameWeapon, ' ', 'z', BitPackingTag.DebugBotStructShotNameWeapon, new uint?(1600U));
		stream.SerializeLimitedString(ref data.AIData.currentOpName, ' ', 'z', BitPackingTag.const_196, new uint?(1600U));
		stream.Serialize(ref data.AIData.hashName, new uint?(1600U));
		stream.Serialize(ref data.AIData.IsAI);
		stream.Serialize(ref data.AIData.HeadPosition);
	}

	// Token: 0x06000B9A RID: 2970 RVA: 0x0017D638 File Offset: 0x0017B838
	public static void smethod_2(ref ActorDataStruct data, ISerializer stream)
	{
		stream.Serialize(ref data.CoverStruct.IdBot);
	}

	// Token: 0x06000B9B RID: 2971 RVA: 0x00293DEC File Offset: 0x00291FEC
	public static void smethod_3(ref ActorDataStruct data, ISerializer stream)
	{
		stream.Serialize(ref data.BotData.Inited);
		stream.SerializeLimitedString(ref data.BotData.Name, ' ', 'z', BitPackingTag.DebugBotStructName, new uint?(1600U));
		stream.Serialize<EBotState>(ref data.BotData.Status);
		stream.SerializeLimitedInt32(ref data.BotData.Request, 0, 8, BitPackingTag.DebugBotStruct2);
		stream.SerializeLimitedInt32(ref data.BotData.MainTactic, 0, 8, BitPackingTag.DebugBotStruct3);
		stream.Serialize(ref data.BotData.StrategyName, new uint?(1600U));
		stream.SerializeLimitedInt32(ref data.BotData.Ammo, -1, 255, BitPackingTag.DebugBotStruct4);
		stream.SerializeLimitedString(ref data.BotData.Target, ' ', 'z', BitPackingTag.DebugBotStructTarget, new uint?(1600U));
		stream.Serialize(ref data.BotData.InCover);
		stream.Serialize(ref data.BotData.GreenType);
		stream.Serialize(ref data.BotData.CoverIndex);
		stream.Serialize(ref data.BotData.UnderFire);
		stream.Serialize(ref data.BotData.IsInSpawnWeapon);
		stream.Serialize(ref data.BotData.Reloading);
		stream.Serialize(ref data.BotData.HaveAxeEnemy);
		stream.Serialize(ref data.BotData.TriangleLoad);
		stream.Serialize(ref data.BotData.Shooting);
		stream.Serialize(ref data.BotData.BotMoverCurrentState);
		stream.Serialize(ref data.BotData.DoorOpenerCurrentDoorPosition);
		stream.Serialize(ref data.BotData.TargetPoint);
		stream.Serialize(ref data.BotData.PositionOnWay);
		stream.SerializeLimitedInt32(ref data.BotData.WayPointsLength, 0, 9, BitPackingTag.DebugBotStruct18);
		if (data.BotData.WayPoints == null || data.BotData.WayPoints.Length < data.BotData.WayPointsLength)
		{
			data.BotData.WayPoints = new Vector3[data.BotData.WayPointsLength];
		}
		for (int i = 0; i < data.BotData.WayPointsLength; i++)
		{
			stream.Serialize(ref data.BotData.WayPoints[i]);
		}
		stream.Serialize(ref data.BotData.VisibleDist);
		stream.Serialize(ref data.BotData.GreenDist);
		stream.SerializeLimitedInt32(ref data.BotData.HourServer, 0, 30, BitPackingTag.DebugBotStruct16);
		stream.Serialize(ref data.BotData.HaveGrenade);
		stream.Serialize(ref data.BotData.IsGoalEnemyVisible);
		stream.Serialize(ref data.BotData.IsFlashed);
		stream.Serialize(ref data.BotData.IsParametesChanged);
		stream.Serialize(ref data.BotData.IsInPronePos);
		stream.Serialize(ref data.BotData.IsLay);
		stream.Serialize(ref data.BotData.PoseLevel);
		stream.Serialize(ref data.BotData.BaseVisibilityChangeSpeed);
		stream.Serialize(ref data.BotData.AccuratySpeed);
		stream.Serialize(ref data.BotData.ScatteringPerMeter);
		stream.Serialize(ref data.BotData.RuntimeVisionEffectK);
		stream.Serialize(ref data.BotData.RuntimeVisionEffectKCur);
		stream.Serialize(ref data.BotData.ScatteringPerMeterCur);
		stream.Serialize(ref data.BotData.ShallRunIfNoAmmo);
		stream.Serialize<BotStandByType>(ref data.BotData.StandBy);
		stream.SerializeLimitedString(ref data.BotData.FightType, ' ', 'z', BitPackingTag.DebugBotStructFightType, new uint?(1600U));
		stream.SerializeLimitedString(ref data.BotData.LayerName, ' ', 'z', BitPackingTag.DebugBotStructNodeInfo, new uint?(1600U));
		stream.SerializeLimitedString(ref data.BotData.NodeName, ' ', 'z', BitPackingTag.DebugBotStructNodeInfo, new uint?(1600U));
		stream.SerializeLimitedInt32(ref data.BotData.NodeRepeats, 0, 511, BitPackingTag.DebugBotStructNodeInfo);
		stream.SerializeLimitedInt32(ref data.BotData.HourServer, 0, 30, BitPackingTag.DebugBotStruct18);
		stream.SerializeLimitedString(ref data.BotData.PrevNodeName, ' ', 'z', BitPackingTag.DebugBotStructNodeInfo, new uint?(1600U));
		stream.SerializeLimitedString(ref data.BotData.Reason, ' ', 'z', BitPackingTag.DebugBotStructNodeReasonInfo, new uint?(1600U));
		stream.SerializeLimitedString(ref data.BotData.PrevNodeExitReason, ' ', 'z', BitPackingTag.DebugBotStructNodeReasonInfo, new uint?(1600U));
		stream.Serialize(ref data.BotData.CustomData, new uint?(1600U));
		stream.Serialize(ref data.BotData.BotRole);
		stream.Serialize(ref data.BotData.BotDifficulty);
		stream.Serialize(ref data.BotData.HasBossToFollow);
		stream.SerializeLimitedInt32(ref data.BotData.HitsOnMe, -1, 2045, BitPackingTag.DebugBotStruct7);
		stream.SerializeLimitedInt32(ref data.BotData.ShootsOnMe, -1, 2045, BitPackingTag.DebugBotStruct8);
		stream.SerializeLimitedInt32(ref data.BotData.Id, 0, 126, BitPackingTag.DebugBotStruct17);
		stream.Serialize(ref data.BotData.UseMeds);
		stream.Serialize(ref data.BotData.PatrolPointStatus);
		stream.Serialize<EPlayerState>(ref data.BotData.PlayerState);
		stream.Serialize(ref data.BotData.CanShootByState);
		stream.Serialize(ref data.BotData.PatrolWayStatus);
		stream.Serialize(ref data.BotData.UseStimulator);
		stream.Serialize(ref data.BotData.UseSurgical);
		stream.Serialize(ref data.BotData.Damaged);
		stream.Serialize(ref data.BotData.HaveMeds);
		stream.Serialize(ref data.BotData.HaveStimulator);
		stream.Serialize(ref data.BotData.HaveSurgical);
		stream.Serialize(ref data.BotData.HaveUnderbarrelLauncher);
		stream.Serialize(ref data.BotData.UnderbarrelLauncherActive);
		stream.Serialize(ref data.BotData.UnderbarrelLauncherHasAmmoInChamber);
		stream.Serialize(ref data.HeathsData.Inited);
		stream.SerializeLimitedInt32(ref data.HeathsData.HealthHead, 0, 16000, BitPackingTag.DebugBotStruct9);
		stream.SerializeLimitedInt32(ref data.HeathsData.HealthBody, 0, 16000, BitPackingTag.DebugBotStruct10);
		stream.SerializeLimitedInt32(ref data.HeathsData.HealthStomach, 0, 16000, BitPackingTag.DebugBotStruct11);
		stream.SerializeLimitedInt32(ref data.HeathsData.HealthLeftLeg, 0, 16000, BitPackingTag.DebugBotStruct12);
		stream.SerializeLimitedInt32(ref data.HeathsData.HealthRightLeg, 0, 16000, BitPackingTag.DebugBotStruct13);
		stream.SerializeLimitedInt32(ref data.HeathsData.HealthLeftArm, 0, 16000, BitPackingTag.DebugBotStruct14);
		stream.SerializeLimitedInt32(ref data.HeathsData.HealthRightArm, 0, 16000, BitPackingTag.DebugBotStruct15);
		stream.SerializeLimitedInt32(ref data.HeathsData.MaxHealthHead, 0, 16000, BitPackingTag.DebugBotStruct9);
		stream.SerializeLimitedInt32(ref data.HeathsData.MaxHealthBody, 0, 16000, BitPackingTag.DebugBotStruct10);
		stream.SerializeLimitedInt32(ref data.HeathsData.MaxHealthStomach, 0, 16000, BitPackingTag.DebugBotStruct11);
		stream.SerializeLimitedInt32(ref data.HeathsData.MaxHealthLeftLeg, 0, 16000, BitPackingTag.DebugBotStruct12);
		stream.SerializeLimitedInt32(ref data.HeathsData.MaxHealthRightLeg, 0, 16000, BitPackingTag.DebugBotStruct13);
		stream.SerializeLimitedInt32(ref data.HeathsData.MaxHealthLeftArm, 0, 16000, BitPackingTag.DebugBotStruct14);
		stream.SerializeLimitedInt32(ref data.HeathsData.MaxHealthRightArm, 0, 16000, BitPackingTag.DebugBotStruct15);
		stream.Serialize(ref data.HeathsData.HealthHeadBL);
		stream.Serialize(ref data.HeathsData.HealthBodyBL);
		stream.Serialize(ref data.HeathsData.HealthStomachBL);
		stream.Serialize(ref data.HeathsData.HealthLeftLegBL);
		stream.Serialize(ref data.HeathsData.HealthRightLegBL);
		stream.Serialize(ref data.HeathsData.HealthLeftArmBL);
		stream.Serialize(ref data.HeathsData.HealthRightArmBL);
		stream.Serialize(ref data.HeathsData.HealthHeadBroken);
		stream.Serialize(ref data.HeathsData.HealthBodyBroken);
		stream.Serialize(ref data.HeathsData.HealthStomachBroken);
		stream.Serialize(ref data.HeathsData.HealthLeftLegBroken);
		stream.Serialize(ref data.HeathsData.HealthRightLegBroken);
		stream.Serialize(ref data.HeathsData.HealthLeftArmBroken);
		stream.Serialize(ref data.HeathsData.HealthRightArmBroken);
		stream.SerializeBits(ref data.HeathsData.EffectsUint, 8);
		stream.SerializeLimitedString(ref data.BotData.GroupId, ' ', 'z', BitPackingTag.DebugbotStructGroupId, new uint?(1600U));
		stream.SerializeLimitedFloat(ref data.HeathsData.Energy, 0f, 400f, 0.1f, BitPackingTag.DebugBotEnergy);
		stream.SerializeLimitedFloat(ref data.HeathsData.Hydration, 0f, 400f, 0.1f, BitPackingTag.DebugBotHydration);
		stream.Serialize(ref data.VisionData.EnemiesCount);
		ref GStruct15[] ptr = ref data.VisionData.EnemiesVisions;
		if (ptr == null)
		{
			ptr = new GStruct15[data.VisionData.EnemiesCount];
		}
		for (int j = 0; j < data.VisionData.EnemiesVisions.Length; j++)
		{
			GStruct15 gstruct = data.VisionData.EnemiesVisions[j];
			stream.Serialize(ref gstruct.Id);
			stream.Serialize(ref gstruct.Visible);
			stream.Serialize(ref gstruct.VisibilityLevel);
			stream.Serialize<EEnemyPartVisibleType>(ref gstruct.VisibleType);
			stream.Serialize(ref gstruct.CanShoot);
			stream.Serialize(ref gstruct.PartsCount);
			ref GStruct16[] ptr2 = ref gstruct.PartVisions;
			if (ptr2 == null)
			{
				ptr2 = new GStruct16[gstruct.PartsCount];
			}
			for (int k = 0; k < gstruct.PartVisions.Length; k++)
			{
				GStruct16 gstruct2 = gstruct.PartVisions[k];
				stream.Serialize(ref gstruct2.RaycastTargetPosition);
				stream.Serialize(ref gstruct2.Visible);
				stream.Serialize(ref gstruct2.VisibilityLevel);
				stream.Serialize(ref gstruct2.VisibilityDuration);
				stream.Serialize<EEnemyPartVisibleType>(ref gstruct2.VisibleType);
				stream.Serialize(ref gstruct2.HasLineOfSight);
				stream.Serialize<ELookObstacleType>(ref gstruct2.BotToTargetObstacleType);
				stream.Serialize(ref gstruct2.BotToTargetHitPosition);
				stream.Serialize(ref gstruct2.ObstaclePenetrationDepth);
				gstruct.PartVisions[k] = gstruct2;
			}
			data.VisionData.EnemiesVisions[j] = gstruct;
		}
	}

	// Token: 0x06000B9C RID: 2972 RVA: 0x00294850 File Offset: 0x00292A50
	public static void smethod_4(ref ActorDataStruct data, ISerializer stream)
	{
		stream.Serialize(ref data.CoverStruct.StartPos);
		stream.SerializeLimitedInt32(ref data.CoverStruct.CheckCoversLength, 0, 511, BitPackingTag.DebugBotStruct19);
		if (data.CoverStruct.CheckCovers == null)
		{
			data.CoverStruct.CheckCovers = new Vector3[data.CoverStruct.CheckCoversLength];
		}
		if (data.CoverStruct.Cause == null)
		{
			data.CoverStruct.Cause = new int[data.CoverStruct.CheckCoversLength];
		}
		for (int i = 0; i < data.CoverStruct.CheckCovers.Length; i++)
		{
			stream.Serialize(ref data.CoverStruct.CheckCovers[i]);
			stream.Serialize(ref data.CoverStruct.Cause[i]);
		}
	}

	// Token: 0x06000B9D RID: 2973 RVA: 0x0017D64B File Offset: 0x0017B84B
	public ActorDataStruct(IAIData aiData, float dist, IPlayer currentPlayer)
	{
		this = default(ActorDataStruct);
		this.method_0(aiData);
		this.Dist = dist;
		this.PlayerOwner = Singleton<GameWorld>.Instance.GetAlivePlayerBridgeByProfileID(currentPlayer.ProfileId);
	}

	// Token: 0x06000B9E RID: 2974 RVA: 0x00294920 File Offset: 0x00292B20
	public void method_0(IAIData aiData)
	{
		this.AIData.Inited = true;
		this.AIData.PowerOfEquipment = aiData.PowerOfEquipment;
		this.AIData.PlaceInfoId = ((aiData.PlaceInfo != null) ? aiData.PlaceInfo.AreaId : 0);
		this.AIData.IsInTree = aiData.IsInTree;
		this.AIData.IsAggressor = aiData.PlayerLoyaltyIsAggressor;
		this.AIData.BossNoAttack = aiData.PlayerLoyaltyBossNoAttack;
		this.AIData.ScavAttacker = aiData.IsScavAttacker;
		this.AIData.CanBeFreeKilled = aiData.PlayerLoyaltyCanBeFreeKilled;
		this.AIData.IsPursuitable = aiData.ShallPursuit;
		this.AIData.IsAxe = aiData.IsAxe;
		this.AIData.Nickname = aiData.PlayerProfileNickname;
		this.AIData.IsAI = aiData.IsAI;
		Player player = aiData.Player;
		if (player != null)
		{
			IHealthController healthController = player.HealthController;
			this.method_3(healthController);
			Player.FirearmController firearmController = player.HandsController as Player.FirearmController;
			if (firearmController == null)
			{
				return;
			}
			int shortNameHash = firearmController.FirearmsAnimator.Animator.GetCurrentAnimatorStateInfo(1).shortNameHash;
			Player.ItemHandsController itemHandsController = player.HandsController as Player.ItemHandsController;
			string currentOpName = (itemHandsController != null) ? itemHandsController.CurrentHandsOperationName : null;
			string hashName = string.Format("{0}|{1}", GClass758.GetAnimStateByNameHash(shortNameHash), shortNameHash);
			this.AIData.currentOpName = currentOpName;
			this.AIData.hashName = hashName;
			if (firearmController.Item != null)
			{
				string shotNameWeapon = firearmController.Item.ShortName.Localized(null);
				this.AIData.shotNameWeapon = shotNameWeapon;
			}
			else
			{
				this.AIData.shotNameWeapon = "No weapon";
			}
		}
		this.AIData.HeadPosition = player.PlayerBones.Head.position;
	}

	// Token: 0x06000B9F RID: 2975 RVA: 0x00294AF8 File Offset: 0x00292CF8
	public ActorDataStruct(BotOwner owner, float dist, IPlayer currentPlayer)
	{
		this = default(ActorDataStruct);
		if (owner.BotState != EBotState.Active)
		{
			return;
		}
		this.method_0(owner.AIData);
		this.PlayerOwner = Singleton<GameWorld>.Instance.GetAlivePlayerBridgeByProfileID(owner.ProfileId);
		this.BotData.Inited = true;
		this.BotData.Name = owner.name;
		this.BotData.Status = owner.BotState;
		this.Dist = dist;
		this.VisionData = default(GStruct14);
		int num = 0;
		int num2 = 0;
		Dictionary<string, GClass634> targetStats = owner.BotPersonalStats.targetStats;
		if (owner.BotPersonalStats.IsEnable)
		{
			GClass634 gclass;
			if (targetStats == null || !targetStats.TryGetValue(currentPlayer.Profile.Id, out gclass))
			{
				goto IL_FE;
			}
			using (Dictionary<int, GClass633>.Enumerator enumerator = gclass.BotDistanceStat.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<int, GClass633> keyValuePair = enumerator.Current;
					num += keyValuePair.Value.hits;
					num2 += keyValuePair.Value.shoots;
				}
				goto IL_FE;
			}
		}
		num = -1;
		num2 = -1;
		IL_FE:
		this.BotData.Id = owner.Id;
		this.BotData.HitsOnMe = num;
		this.BotData.ShootsOnMe = num2;
		if (owner.Mover != null)
		{
			this.BotData.LookDirType = owner.Steering.SteeringMode.ToString();
		}
		Player.FirearmController firearmController = owner.GetPlayer.HandsController as Player.FirearmController;
		if (firearmController != null)
		{
			int chamberAmmoCount = firearmController.Item.ChamberAmmoCount;
			int currentMagazineCount = firearmController.Item.GetCurrentMagazineCount();
			this.BotData.Ammo = chamberAmmoCount + currentMagazineCount;
		}
		else
		{
			this.BotData.Ammo = -1;
		}
		this.BotData.Ammo = Mathf.Clamp(this.BotData.Ammo, 0, 255);
		this.BotData.BotRole = (int)owner.Profile.Info.Settings.Role;
		BotOwner botOwner;
		this.BotData.HasBossToFollow = owner.BotsGroup.HaveBoss(out botOwner);
		this.BotData.LayerName = owner.Brain.ActiveLayerName();
		this.BotData.NodeRepeats = Mathf.Clamp(owner.Brain.NodeRepeats(), 0, 511);
		this.BotData.NodeName = owner.Brain.GetLastNode();
		this.BotData.PrevNodeName = owner.Brain.Agent.PrevNode;
		this.BotData.Reason = owner.Brain.GetActiveNodeReason();
		this.BotData.PrevNodeExitReason = owner.Brain.Agent.EndReason;
		this.BotData.CustomData = owner.Brain.Agent.GetCustomData();
		this.BotData.GroupId = string.Format("{0} {1}", owner.BotsGroup.Id, owner.BotsGroup.Name);
		this.method_9(owner);
		if (owner.StandBy.CanDoStandBy)
		{
			this.BotData.StandBy = owner.StandBy.StandByType;
		}
		else
		{
			this.BotData.StandBy = BotStandByType.none;
		}
		IHealthController healthController = owner.GetPlayer.HealthController;
		this.method_3(healthController);
		this.method_1(owner);
		if (owner.Memory != null)
		{
			this.BotData.VisibleDist = owner.LookSensor.VisibleDist;
			this.BotData.HourServer = owner.LookSensor.HourServer;
			this.BotData.MainTactic = (int)owner.Tactic.Tactic;
			this.BotData.StrategyName = owner.Brain.BaseBrain.ShortName();
			if (owner.Memory.GoalEnemy != null)
			{
				this.BotData.GreenDist = owner.Memory.GoalEnemy.GetBodyPartVision().ObstaclePenetrationDepth;
				this.BotData.GreenType = owner.Memory.GoalEnemy.GetBodyPartVision().ObstacleType;
				this.BotData.Target = owner.Memory.GoalEnemy.ToString();
			}
			else if (owner.Memory.GoalTarget.HavePlaceTarget())
			{
				this.BotData.Target = owner.Memory.GoalTarget.ToString();
			}
			else
			{
				this.BotData.Target = "Patrol->";
			}
			this.BotData.HaveSurgical = owner.Medecine.SurgicalKit.HaveSmth2Use;
			this.BotData.HaveMeds = owner.Medecine.FirstAid.HaveSmth2Use;
			this.BotData.Damaged = owner.Medecine.FirstAid.Damaged;
			this.BotData.HaveStimulator = owner.Medecine.Stimulators.HaveSmt;
			this.BotData.UseStimulator = owner.Medecine.Stimulators.Using;
			this.BotData.UseSurgical = owner.Medecine.SurgicalKit.Using;
			this.BotData.CanShootByState = owner.ShootData.CanShootByState;
			this.BotData.PlayerState = owner.GetPlayer.MovementContext.CurrentState.Name;
			this.BotData.UseMeds = owner.Medecine.Using;
			this.BotData.InCover = owner.Memory.IsInCover;
			this.BotData.CoverIndex = ((owner.Memory.BotCurrentCoverInfo.CovPoint != null) ? owner.Memory.BotCurrentCoverInfo.CovPoint.Id : -1);
			this.BotData.UnderFire = owner.Memory.IsUnderFire;
			this.BotData.Reloading = owner.WeaponManager.Reload.Reloading;
			this.BotData.IsProblem = owner.Brain.IsProblem();
			this.BotData.HaveAxeEnemy = owner.EnemiesController.HavePursuitableEnemy;
			this.BotData.IsInSpawnWeapon = owner.WeaponManager.Stationary.IsInSpawnState;
			BotRequestController botRequestController = owner.BotRequestController;
			this.BotData.IsFlashed = owner.FlashGrenade.IsFlashed;
			this.BotData.IsLay = owner.BotLay.IsLay;
			this.BotData.IsInPronePos = owner.GetPlayer.MovementContext.IsInPronePose;
			this.BotData.IsParametesChanged = owner.Settings.Current.IsParametersChanged();
			this.BotData.PoseLevel = owner.GetPlayer.PoseLevel;
			this.BotData.Request = ((botRequestController.CurRequest != null) ? 2 : ((owner.AIData.AskRequests.ActivatedRequest != null) ? 1 : 0));
			this.BotData.IsGoalEnemyVisible = (owner.Memory.GoalEnemy != null && owner.Memory.GoalEnemy.IsVisible);
			this.BotData.CanShoot = (owner.Memory.GoalEnemy != null && owner.Memory.GoalEnemy.CanShoot);
			this.BotData.InBuildingMe = (owner.AIData.EnvironmentId > 0);
			this.BotData.InBuildingTarget = (owner.Memory.GoalEnemy != null && owner.Memory.GoalEnemy.Person.AIData.EnvironmentId > 0);
			this.BotData.IsGoalEnemyVisible = (owner.Memory.GoalEnemy != null && owner.Memory.GoalEnemy.IsVisible);
			this.BotData.CanLookThoughtGrass = owner.LookSensor.CurLookThroughGrass;
			this.BotData.Shooting = owner.ShootData.Shooting;
			this.BotData.HaveGrenade = owner.WeaponManager.Grenades.HaveGrenade;
			LauncherItemClass underbarrelWeapon;
			if (owner.WeaponManager.UnderbarrelLauncherController.TryGetUnderbarrelWeapon(out underbarrelWeapon))
			{
				this.BotData.HaveUnderbarrelLauncher = true;
				this.BotData.UnderbarrelLauncherActive = owner.WeaponManager.UnderbarrelLauncherController.IsActive;
				this.BotData.UnderbarrelLauncherHasAmmoInChamber = BotUnderbarrelLauncherController.HasAmmoInChamber(underbarrelWeapon);
			}
			else
			{
				this.BotData.HaveUnderbarrelLauncher = false;
				this.BotData.UnderbarrelLauncherActive = false;
				this.BotData.UnderbarrelLauncherHasAmmoInChamber = false;
			}
			if (owner.Mover != null)
			{
				this.BotData.BotMoverCurrentState = (int)owner.Mover.CurrentState;
			}
			if (owner.DoorOpener.HaveDoorToOpen)
			{
				this.BotData.DoorOpenerCurrentDoorPosition = owner.DoorOpener.LookPoint;
			}
			else
			{
				this.BotData.DoorOpenerCurrentDoorPosition = Vector3.zero;
			}
			this.BotData.TargetPoint = this.method_5(owner);
			this.BotData.PositionOnWay = owner.Mover.PositionOnWay;
			this.BotData.WayPoints = this.method_4(owner);
			this.BotData.WayPointsLength = this.BotData.WayPoints.Length;
			this.method_8(owner);
			return;
		}
		this.BotData.MainTactic = 0;
		this.BotData.Target = "";
		this.BotData.InCover = false;
	}

	// Token: 0x06000BA0 RID: 2976 RVA: 0x0029541C File Offset: 0x0029361C
	public void method_1(BotOwner owner)
	{
		DebugCoverFindGraphClosests lastDebugClosest = owner.CoverSearchInfo.LastDebugClosest;
		DebugCoverFindGraphSearchData lastDebugFunc = owner.CoverSearchInfo.LastDebugFunc;
		if (lastDebugFunc == null && lastDebugClosest == null)
		{
			return;
		}
		if (lastDebugFunc == null)
		{
			this.method_2(lastDebugClosest);
			return;
		}
		if (lastDebugClosest == null)
		{
			this.method_2(lastDebugFunc);
			return;
		}
		if (lastDebugClosest.TimeSetted >= lastDebugFunc.TimeSetted)
		{
			this.method_2(lastDebugFunc);
		}
	}

	// Token: 0x06000BA1 RID: 2977 RVA: 0x00295474 File Offset: 0x00293674
	public void method_2(Interface0 info)
	{
		if (info == null)
		{
			return;
		}
		this.CoverStruct.Time = Time.time;
		List<GroupPointSearchData> @checked = info.Checked;
		int num = Mathf.Min(@checked.Count, 15);
		this.CoverStruct.CheckCovers = new Vector3[num];
		this.CoverStruct.Cause = new int[num];
		this.CoverStruct.CheckCoversLength = num;
		this.CoverStruct.StartPos = info.PositionStart;
		for (int i = 0; i < num; i++)
		{
			GroupPointSearchData groupPointSearchData = @checked[i];
			this.CoverStruct.CheckCovers[i] = groupPointSearchData.Point.Position;
			this.CoverStruct.Cause[i] = (int)groupPointSearchData.Cause;
		}
	}

	// Token: 0x06000BA2 RID: 2978 RVA: 0x0029552C File Offset: 0x0029372C
	public void method_3(IHealthController healthController)
	{
		this.HeathsData.Inited = true;
		this.HeathsData.HealthHeadBL = this.method_6(healthController, EBodyPart.Head);
		this.HeathsData.HealthBodyBL = this.method_6(healthController, EBodyPart.Chest);
		this.HeathsData.HealthStomachBL = this.method_6(healthController, EBodyPart.Stomach);
		this.HeathsData.HealthLeftLegBL = this.method_6(healthController, EBodyPart.LeftLeg);
		this.HeathsData.HealthRightLegBL = this.method_6(healthController, EBodyPart.RightLeg);
		this.HeathsData.HealthLeftArmBL = this.method_6(healthController, EBodyPart.LeftArm);
		this.HeathsData.HealthRightArmBL = this.method_6(healthController, EBodyPart.RightArm);
		this.HeathsData.HealthHead = (int)healthController.GetBodyPartHealth(EBodyPart.Head, false).Current;
		this.HeathsData.HealthBody = (int)healthController.GetBodyPartHealth(EBodyPart.Chest, false).Current;
		this.HeathsData.HealthStomach = (int)healthController.GetBodyPartHealth(EBodyPart.Stomach, false).Current;
		this.HeathsData.HealthLeftArm = (int)healthController.GetBodyPartHealth(EBodyPart.LeftArm, false).Current;
		this.HeathsData.HealthRightArm = (int)healthController.GetBodyPartHealth(EBodyPart.RightArm, false).Current;
		this.HeathsData.HealthRightLeg = (int)healthController.GetBodyPartHealth(EBodyPart.RightLeg, false).Current;
		this.HeathsData.HealthLeftLeg = (int)healthController.GetBodyPartHealth(EBodyPart.LeftLeg, false).Current;
		this.HeathsData.MaxHealthHead = (int)healthController.GetBodyPartHealth(EBodyPart.Head, false).Maximum;
		this.HeathsData.MaxHealthBody = (int)healthController.GetBodyPartHealth(EBodyPart.Chest, false).Maximum;
		this.HeathsData.MaxHealthStomach = (int)healthController.GetBodyPartHealth(EBodyPart.Stomach, false).Maximum;
		this.HeathsData.MaxHealthLeftArm = (int)healthController.GetBodyPartHealth(EBodyPart.LeftArm, false).Maximum;
		this.HeathsData.MaxHealthRightArm = (int)healthController.GetBodyPartHealth(EBodyPart.RightArm, false).Maximum;
		this.HeathsData.MaxHealthRightLeg = (int)healthController.GetBodyPartHealth(EBodyPart.RightLeg, false).Maximum;
		this.HeathsData.MaxHealthLeftLeg = (int)healthController.GetBodyPartHealth(EBodyPart.LeftLeg, false).Maximum;
		this.HeathsData.Effects = ActorDataStruct.smethod_5(healthController.GetAllActiveEffects(EBodyPart.Common));
		this.HeathsData.Energy = healthController.Energy.Current;
		this.HeathsData.Hydration = healthController.Hydration.Current;
	}

	// Token: 0x06000BA3 RID: 2979 RVA: 0x0017D678 File Offset: 0x0017B878
	public Vector3[] method_4(BotOwner owner)
	{
		return owner.Mover.GetWayPoints(8);
	}

	// Token: 0x06000BA4 RID: 2980 RVA: 0x0029576C File Offset: 0x0029396C
	public Vector3 method_5(BotOwner owner)
	{
		if (owner.Mover.TargetPoint == null)
		{
			return owner.Position;
		}
		return owner.Mover.TargetPoint.Value;
	}

	// Token: 0x06000BA5 RID: 2981 RVA: 0x0017D686 File Offset: 0x0017B886
	public bool method_6(IHealthController owner, EBodyPart part)
	{
		return owner.FindActiveEffect<GInterface341>(part) != null;
	}

	// Token: 0x06000BA6 RID: 2982 RVA: 0x0017D692 File Offset: 0x0017B892
	public bool method_7(BotOwner owner, EBodyPart part)
	{
		return owner.GetPlayer.HealthController.IsBodyPartBroken(part);
	}

	// Token: 0x06000BA7 RID: 2983 RVA: 0x0017D6A5 File Offset: 0x0017B8A5
	public void method_8(BotOwner owner)
	{
		this.BotData.ShallRunIfNoAmmo = owner.Memory.ShallRunIfNoAmmo;
	}

	// Token: 0x06000BA8 RID: 2984 RVA: 0x002957A8 File Offset: 0x002939A8
	public void method_9(BotOwner owner)
	{
		this.BotData.BaseVisibilityChangeSpeed = owner.Settings.FileSettings.Look.VISIBILITY_CHANGE_SPEED;
		this.BotData.ScatteringPerMeter = owner.Settings.FileSettings.Core.ScatteringPerMeter;
		this.BotData.AccuratySpeed = owner.Settings.FileSettings.Core.AccuratySpeed;
		this.BotData.RuntimeVisionEffectKCur = owner.Settings.Current.RuntimeVisionEffectsK;
		this.BotData.RuntimeVisionEffectK = owner.Settings.Current.RuntimeVisionEffectsK;
		this.BotData.ScatteringPerMeterCur = owner.Settings.Current.CurrentScattering;
	}

	// Token: 0x06000BA9 RID: 2985 RVA: 0x00295868 File Offset: 0x00293A68
	public static EDebugBotEffect smethod_5(IEnumerable<IEffect> activeEffects)
	{
		EDebugBotEffect edebugBotEffect = EDebugBotEffect.None;
		foreach (IEffect effect in activeEffects)
		{
			if (effect is GInterface360)
			{
				edebugBotEffect |= EDebugBotEffect.Stun;
			}
			if (effect is GInterface354)
			{
				edebugBotEffect |= EDebugBotEffect.BurnEyes;
			}
			if (effect is GInterface341)
			{
				edebugBotEffect |= EDebugBotEffect.Bleed;
			}
			if (effect is GInterface342)
			{
				edebugBotEffect |= EDebugBotEffect.Fracture;
			}
			if (effect is GInterface358)
			{
				edebugBotEffect |= EDebugBotEffect.Painkiller;
			}
			if (effect is GInterface346)
			{
				edebugBotEffect |= EDebugBotEffect.Intoxication;
			}
		}
		return edebugBotEffect;
	}

	// Token: 0x04000A30 RID: 2608
	public const int MAX_HEALTH = 16000;

	// Token: 0x04000A31 RID: 2609
	public const int MAX_WAY_POINTS = 8;

	// Token: 0x04000A32 RID: 2610
	public BotDataStruct BotData;

	// Token: 0x04000A33 RID: 2611
	public GStruct12 AIData;

	// Token: 0x04000A34 RID: 2612
	public GStruct17 HeathsData;

	// Token: 0x04000A35 RID: 2613
	public GStruct13 CoverStruct;

	// Token: 0x04000A36 RID: 2614
	public GStruct14 VisionData;

	// Token: 0x04000A37 RID: 2615
	public float Dist;

	// Token: 0x04000A38 RID: 2616
	public IPlayerOwner PlayerOwner;

	// Token: 0x04000A39 RID: 2617
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04000A3A RID: 2618
	public bool CanLookThoughtGrass;

	// Token: 0x04000A3B RID: 2619
	public bool InBuildingTarget;

	// Token: 0x04000A3C RID: 2620
	public bool InBuildingMe;

	// Token: 0x04000A3D RID: 2621
	public bool CanShoot;

	// Token: 0x02002233 RID: 8755
	[CompilerGenerated]
	public class Class131
	{
		// Token: 0x06010DAC RID: 69036 RVA: 0x0022F3FB File Offset: 0x0022D5FB
		public void method_0(IPlayer obj)
		{
			this.cache.IsLeavedOrDead = true;
			this.player.iPlayer.OnIPlayerDeadOrUnspawn -= this.method_0;
		}

		// Token: 0x0400D01C RID: 53276
		public ActorDataStruct cache;

		// Token: 0x0400D01D RID: 53277
		public IPlayerOwner player;
	}
}
