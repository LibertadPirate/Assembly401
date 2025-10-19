using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Customization;
using JetBrains.Annotations;

// Token: 0x02000FCE RID: 4046
public class CustomizationSolverClass
{
	// Token: 0x06007D6B RID: 32107 RVA: 0x0046CD74 File Offset: 0x0046AF74
	public CustomizationSolverClass(Dictionary<MongoID, GClass3672> customizationTemplates)
	{
		foreach (KeyValuePair<MongoID, GClass3672> keyValuePair in customizationTemplates)
		{
			MongoID mongoID;
			GClass3672 gclass;
			keyValuePair.Deconstruct(out mongoID, out gclass);
			MongoID key = mongoID;
			GClass3672 gclass2 = gclass;
			GClass3678 gclass3 = gclass2 as GClass3678;
			if (gclass3 == null)
			{
				GClass3677 gclass4 = gclass2 as GClass3677;
				if (gclass4 == null)
				{
					GClass3682 gclass5 = gclass2 as GClass3682;
					if (gclass5 == null)
					{
						GClass3681 gclass6 = gclass2 as GClass3681;
						if (gclass6 == null)
						{
							GClass3674 gclass7 = gclass2 as GClass3674;
							if (gclass7 == null)
							{
								GClass3675 gclass8 = gclass2 as GClass3675;
								if (gclass8 == null)
								{
									GClass3679 gclass9 = gclass2 as GClass3679;
									if (gclass9 == null)
									{
										GClass3680 gclass10 = gclass2 as GClass3680;
										if (gclass10 == null)
										{
											GClass3676 gclass11 = gclass2 as GClass3676;
											if (gclass11 != null)
											{
												this.Dictionary_7.Add(key, gclass11);
											}
										}
										else
										{
											this.Dictionary_9.Add(key, gclass10);
										}
									}
									else
									{
										this.Dictionary_8.Add(key, gclass9);
									}
								}
								else
								{
									this.Dictionary_6.Add(key, gclass8);
								}
							}
							else
							{
								this.Dictionary_4.Add(key, gclass7);
							}
						}
						else
						{
							this.Dictionary_3.Add(key, gclass6);
						}
					}
					else
					{
						this.Dictionary_2.Add(key, gclass5);
					}
				}
				else
				{
					this.Dictionary_1.Add(key, gclass4);
				}
			}
			else
			{
				this.Dictionary_5.Add(key, gclass3);
			}
			this.Dictionary_0.Add(key, gclass2.Category);
		}
	}

	// Token: 0x17001297 RID: 4759
	// (get) Token: 0x06007D6C RID: 32108 RVA: 0x001CBBC5 File Offset: 0x001C9DC5
	public GClass3677[] ClothingTemplates
	{
		get
		{
			return this.Dictionary_1.Values.ToArray<GClass3677>();
		}
	}

	// Token: 0x17001298 RID: 4760
	// (get) Token: 0x06007D6D RID: 32109 RVA: 0x001CBBD7 File Offset: 0x001C9DD7
	public IReadOnlyCollection<GClass1852> AvailableCustomizations
	{
		get
		{
			return this.HashSet_0;
		}
	}

	// Token: 0x06007D6E RID: 32110 RVA: 0x0046CF7C File Offset: 0x0046B17C
	public IEnumerable<GClass3682> GetAvailableSuites(EPlayerSide playerSide)
	{
		CustomizationSolverClass.Class1137 @class = new CustomizationSolverClass.Class1137();
		@class.CustomizationSolverClass = this;
		@class.playerSide = playerSide;
		return this.method_1(ECustomizationType.Suite).Select(new Func<GClass1852, GClass3682>(@class.method_0)).Where(new Func<GClass3682, bool>(@class.method_1));
	}

	// Token: 0x06007D6F RID: 32111 RVA: 0x0046CFC8 File Offset: 0x0046B1C8
	public IEnumerable<GClass3674> GetAvailableDogTags(EPlayerSide playerSide)
	{
		CustomizationSolverClass.Class1138 @class = new CustomizationSolverClass.Class1138();
		@class.CustomizationSolverClass = this;
		@class.playerSide = playerSide;
		return this.method_1(ECustomizationType.DogTag).Select(new Func<GClass1852, GClass3674>(@class.method_0)).Where(new Func<GClass3674, bool>(@class.method_1));
	}

	// Token: 0x06007D70 RID: 32112 RVA: 0x0046D014 File Offset: 0x0046B214
	public IEnumerable<GClass3675> GetAvailableGestures(EPlayerSide playerSide)
	{
		CustomizationSolverClass.Class1139 @class = new CustomizationSolverClass.Class1139();
		@class.CustomizationSolverClass = this;
		@class.playerSide = playerSide;
		return this.method_1(ECustomizationType.Gesture).Select(new Func<GClass1852, GClass3675>(@class.method_0)).Where(new Func<GClass3675, bool>(@class.method_1));
	}

	// Token: 0x06007D71 RID: 32113 RVA: 0x0046D060 File Offset: 0x0046B260
	public IEnumerable<GClass3676> GetAvailableEnvironmentUIs(EPlayerSide playerSide)
	{
		CustomizationSolverClass.Class1140 @class = new CustomizationSolverClass.Class1140();
		@class.CustomizationSolverClass = this;
		@class.playerSide = playerSide;
		return this.method_1(ECustomizationType.Environment).Select(new Func<GClass1852, GClass3676>(@class.method_0)).Where(new Func<GClass3676, bool>(@class.method_1));
	}

	// Token: 0x06007D72 RID: 32114 RVA: 0x0046D0AC File Offset: 0x0046B2AC
	public IEnumerable<GClass3678> GetAvailableHeads(EPlayerSide playerSide)
	{
		CustomizationSolverClass.Class1141 @class = new CustomizationSolverClass.Class1141();
		@class.CustomizationSolverClass = this;
		@class.playerSide = playerSide;
		return this.method_1(ECustomizationType.Head).Select(new Func<GClass1852, GClass3678>(@class.method_0)).Where(new Func<GClass3678, bool>(@class.method_1));
	}

	// Token: 0x06007D73 RID: 32115 RVA: 0x0046D0F8 File Offset: 0x0046B2F8
	public IEnumerable<GClass3681> GetAvailableVoices(EPlayerSide playerSide)
	{
		CustomizationSolverClass.Class1142 @class = new CustomizationSolverClass.Class1142();
		@class.CustomizationSolverClass = this;
		@class.playerSide = playerSide;
		return this.method_1(ECustomizationType.Voice).Select(new Func<GClass1852, GClass3681>(@class.method_0)).Where(new Func<GClass3681, bool>(@class.method_1));
	}

	// Token: 0x06007D74 RID: 32116 RVA: 0x0046D144 File Offset: 0x0046B344
	public IEnumerable<GClass3679> GetAvailableHideoutCustomizationItems()
	{
		return this.HashSet_0.Where(new Func<GClass1852, bool>(CustomizationSolverClass.Class1136.class1136_0.method_0)).Select(new Func<GClass1852, GClass3679>(this.method_2)).Where(new Func<GClass3679, bool>(CustomizationSolverClass.Class1136.class1136_0.method_1));
	}

	// Token: 0x06007D75 RID: 32117 RVA: 0x001CBBDF File Offset: 0x001C9DDF
	public IEnumerable<GClass3680> GetAvailableHideoutMannequinPoses()
	{
		return this.method_1(ECustomizationType.MannequinPose).Select(new Func<GClass1852, GClass3680>(this.method_3)).Where(new Func<GClass3680, bool>(CustomizationSolverClass.Class1136.class1136_0.method_2));
	}

	// Token: 0x17001299 RID: 4761
	// (get) Token: 0x06007D76 RID: 32118 RVA: 0x001CBC1E File Offset: 0x001C9E1E
	public IEnumerable<GClass3679> HideoutCustomizationItems
	{
		get
		{
			return this.Dictionary_8.Values;
		}
	}

	// Token: 0x1700129A RID: 4762
	// (get) Token: 0x06007D77 RID: 32119 RVA: 0x001CBC2B File Offset: 0x001C9E2B
	public IEnumerable<GClass3680> HideoutMannequinPoses
	{
		get
		{
			return this.Dictionary_9.Values;
		}
	}

	// Token: 0x06007D78 RID: 32120 RVA: 0x001CBC38 File Offset: 0x001C9E38
	[CanBeNull]
	public ResourceKey GetBundle(MongoID templateId)
	{
		GClass3677 item = this.GetItem(templateId);
		if (item == null)
		{
			return null;
		}
		return item.Prefab;
	}

	// Token: 0x06007D79 RID: 32121 RVA: 0x0046D1B0 File Offset: 0x0046B3B0
	public GStruct431 GetWatchBundle(MongoID templateId)
	{
		GClass3677 gclass;
		if (!this.Dictionary_1.TryGetValue(templateId, out gclass))
		{
			return default(GStruct431);
		}
		return new GStruct431
		{
			WatchPrefab = gclass.WatchPrefab,
			WatchPosition = gclass.WatchPosition,
			WatchRotation = gclass.WatchRotation
		};
	}

	// Token: 0x06007D7A RID: 32122 RVA: 0x0046D208 File Offset: 0x0046B408
	public bool HasIntegratedArmor(MongoID templateId)
	{
		GClass3677 gclass;
		return this.Dictionary_1.TryGetValue(templateId, out gclass) && gclass.IntegratedArmorVest;
	}

	// Token: 0x06007D7B RID: 32123 RVA: 0x0046D230 File Offset: 0x0046B430
	[CanBeNull]
	public GClass3677 GetItem(MongoID templateId)
	{
		GClass3677 result;
		if (this.Dictionary_1.TryGetValue(templateId, out result))
		{
			return result;
		}
		GClass3678 result2;
		if (this.Dictionary_5.TryGetValue(templateId, out result2))
		{
			return result2;
		}
		return null;
	}

	// Token: 0x06007D7C RID: 32124 RVA: 0x001CBC4C File Offset: 0x001C9E4C
	[CanBeNull]
	public GClass3682 GetSuite(MongoID suiteId)
	{
		return this.method_0<GClass3682>(suiteId, this.Dictionary_2);
	}

	// Token: 0x06007D7D RID: 32125 RVA: 0x001CBC5B File Offset: 0x001C9E5B
	public GClass3674 GetDogTag(MongoID dogTagId)
	{
		return this.method_0<GClass3674>(dogTagId, this.Dictionary_4);
	}

	// Token: 0x06007D7E RID: 32126 RVA: 0x0046D264 File Offset: 0x0046B464
	public T method_0<T>(MongoID id, Dictionary<MongoID, T> dictionary) where T : GClass3672
	{
		T result;
		dictionary.TryGetValue(id, out result);
		return result;
	}

	// Token: 0x06007D7F RID: 32127 RVA: 0x0046D27C File Offset: 0x0046B47C
	public void SetAvailableCustomizations(IEnumerable<GClass1852> availableSuites, bool overrideExisting = false)
	{
		if (overrideExisting)
		{
			this.HashSet_0.Clear();
		}
		foreach (GClass1852 item in availableSuites.EmptyIfNull<GClass1852>())
		{
			this.HashSet_0.Add(item);
		}
	}

	// Token: 0x06007D80 RID: 32128 RVA: 0x0046D2E0 File Offset: 0x0046B4E0
	public bool IsCustomizationAvailable(MongoID suiteId)
	{
		CustomizationSolverClass.Class1143 @class = new CustomizationSolverClass.Class1143();
		@class.suiteId = suiteId;
		return this.HashSet_0.Any(new Func<GClass1852, bool>(@class.method_0));
	}

	// Token: 0x06007D81 RID: 32129 RVA: 0x0046D314 File Offset: 0x0046B514
	public IEnumerable<GClass1852> method_1(ECustomizationType type)
	{
		CustomizationSolverClass.Class1144 @class = new CustomizationSolverClass.Class1144();
		@class.type = type;
		return this.HashSet_0.Where(new Func<GClass1852, bool>(@class.method_0));
	}

	// Token: 0x06007D82 RID: 32130 RVA: 0x0046D348 File Offset: 0x0046B548
	public GClass3672 GetAnyCustomizationItem(MongoID id)
	{
		GClass3677 result;
		if (this.Dictionary_1.TryGetValue(id, out result))
		{
			return result;
		}
		GClass3681 result2;
		if (this.Dictionary_3.TryGetValue(id, out result2))
		{
			return result2;
		}
		GClass3682 result3;
		if (this.Dictionary_2.TryGetValue(id, out result3))
		{
			return result3;
		}
		GClass3674 result4;
		if (this.Dictionary_4.TryGetValue(id, out result4))
		{
			return result4;
		}
		GClass3679 result5;
		if (this.Dictionary_8.TryGetValue(id, out result5))
		{
			return result5;
		}
		GClass3680 result6;
		if (this.Dictionary_9.TryGetValue(id, out result6))
		{
			return result6;
		}
		GClass3675 result7;
		if (this.Dictionary_6.TryGetValue(id, out result7))
		{
			return result7;
		}
		GClass3678 result8;
		if (this.Dictionary_5.TryGetValue(id, out result8))
		{
			return result8;
		}
		GClass3676 result9;
		if (this.Dictionary_7.TryGetValue(id, out result9))
		{
			return result9;
		}
		return null;
	}

	// Token: 0x06007D83 RID: 32131 RVA: 0x001CBC6A File Offset: 0x001C9E6A
	public bool GetCustomizationCategory(MongoID itemId, out ECustomizationItemCategory category)
	{
		return this.Dictionary_0.TryGetValue(itemId, out category);
	}

	// Token: 0x06007D84 RID: 32132 RVA: 0x001CBC79 File Offset: 0x001C9E79
	public GClass3681 GetVoice(MongoID voiceId)
	{
		return this.Dictionary_3.GetValueOrDefault(voiceId);
	}

	// Token: 0x06007D85 RID: 32133 RVA: 0x001CBC87 File Offset: 0x001C9E87
	[CompilerGenerated]
	public GClass3679 method_2(GClass1852 item)
	{
		return this.method_0<GClass3679>(item.Id, this.Dictionary_8);
	}

	// Token: 0x06007D86 RID: 32134 RVA: 0x001CBC9B File Offset: 0x001C9E9B
	[CompilerGenerated]
	public GClass3680 method_3(GClass1852 pose)
	{
		return this.method_0<GClass3680>(pose.Id, this.Dictionary_9);
	}

	// Token: 0x04006AA1 RID: 27297
	[NonSerialized]
	public Dictionary<MongoID, ECustomizationItemCategory> Dictionary_0 = new Dictionary<MongoID, ECustomizationItemCategory>();

	// Token: 0x04006AA2 RID: 27298
	[NonSerialized]
	public Dictionary<MongoID, GClass3677> Dictionary_1 = new Dictionary<MongoID, GClass3677>();

	// Token: 0x04006AA3 RID: 27299
	[NonSerialized]
	public Dictionary<MongoID, GClass3682> Dictionary_2 = new Dictionary<MongoID, GClass3682>();

	// Token: 0x04006AA4 RID: 27300
	[NonSerialized]
	public Dictionary<MongoID, GClass3681> Dictionary_3 = new Dictionary<MongoID, GClass3681>();

	// Token: 0x04006AA5 RID: 27301
	[NonSerialized]
	public Dictionary<MongoID, GClass3674> Dictionary_4 = new Dictionary<MongoID, GClass3674>();

	// Token: 0x04006AA6 RID: 27302
	[NonSerialized]
	public Dictionary<MongoID, GClass3678> Dictionary_5 = new Dictionary<MongoID, GClass3678>();

	// Token: 0x04006AA7 RID: 27303
	[NonSerialized]
	public Dictionary<MongoID, GClass3675> Dictionary_6 = new Dictionary<MongoID, GClass3675>();

	// Token: 0x04006AA8 RID: 27304
	[NonSerialized]
	public Dictionary<MongoID, GClass3676> Dictionary_7 = new Dictionary<MongoID, GClass3676>();

	// Token: 0x04006AA9 RID: 27305
	[NonSerialized]
	public Dictionary<MongoID, GClass3679> Dictionary_8 = new Dictionary<MongoID, GClass3679>();

	// Token: 0x04006AAA RID: 27306
	[NonSerialized]
	public Dictionary<MongoID, GClass3680> Dictionary_9 = new Dictionary<MongoID, GClass3680>();

	// Token: 0x04006AAB RID: 27307
	[NonSerialized]
	public HashSet<GClass1852> HashSet_0 = new HashSet<GClass1852>();

	// Token: 0x0200291D RID: 10525
	[CompilerGenerated]
	[Serializable]
	public class Class1136
	{
		// Token: 0x060121FA RID: 74234 RVA: 0x0067D26C File Offset: 0x0067B46C
		public bool method_0(GClass1852 c)
		{
			ECustomizationType type = c.Type;
			return type == ECustomizationType.Floor || type == ECustomizationType.Wall || type == ECustomizationType.Ceiling || type == ECustomizationType.ShootingRangeMark;
		}

		// Token: 0x060121FB RID: 74235 RVA: 0x0023D10E File Offset: 0x0023B30E
		public bool method_1(GClass3679 item)
		{
			return item != null;
		}

		// Token: 0x060121FC RID: 74236 RVA: 0x0023D114 File Offset: 0x0023B314
		public bool method_2(GClass3680 pose)
		{
			return pose != null;
		}

		// Token: 0x0400EC0B RID: 60427
		public static readonly CustomizationSolverClass.Class1136 class1136_0 = new CustomizationSolverClass.Class1136();

		// Token: 0x0400EC0C RID: 60428
		public static Func<GClass1852, bool> func_0;

		// Token: 0x0400EC0D RID: 60429
		public static Func<GClass3679, bool> func_1;

		// Token: 0x0400EC0E RID: 60430
		public static Func<GClass3680, bool> func_2;
	}

	// Token: 0x0200291E RID: 10526
	[CompilerGenerated]
	public class Class1137
	{
		// Token: 0x060121FE RID: 74238 RVA: 0x0023D122 File Offset: 0x0023B322
		public GClass3682 method_0(GClass1852 suite)
		{
			return this.CustomizationSolverClass.method_0<GClass3682>(suite.Id, this.CustomizationSolverClass.Dictionary_2);
		}

		// Token: 0x060121FF RID: 74239 RVA: 0x0023D140 File Offset: 0x0023B340
		public bool method_1(GClass3682 suite)
		{
			return suite != null && suite.Side.Contains(this.playerSide);
		}

		// Token: 0x0400EC0F RID: 60431
		public CustomizationSolverClass CustomizationSolverClass;

		// Token: 0x0400EC10 RID: 60432
		public EPlayerSide playerSide;
	}

	// Token: 0x0200291F RID: 10527
	[CompilerGenerated]
	public class Class1138
	{
		// Token: 0x06012201 RID: 74241 RVA: 0x0023D160 File Offset: 0x0023B360
		public GClass3674 method_0(GClass1852 dogTag)
		{
			return this.CustomizationSolverClass.method_0<GClass3674>(dogTag.Id, this.CustomizationSolverClass.Dictionary_4);
		}

		// Token: 0x06012202 RID: 74242 RVA: 0x0023D17E File Offset: 0x0023B37E
		public bool method_1(GClass3674 dogTag)
		{
			return dogTag != null && dogTag.Side.Contains(this.playerSide);
		}

		// Token: 0x0400EC11 RID: 60433
		public CustomizationSolverClass CustomizationSolverClass;

		// Token: 0x0400EC12 RID: 60434
		public EPlayerSide playerSide;
	}

	// Token: 0x02002920 RID: 10528
	[CompilerGenerated]
	public class Class1139
	{
		// Token: 0x06012204 RID: 74244 RVA: 0x0023D19E File Offset: 0x0023B39E
		public GClass3675 method_0(GClass1852 gesture)
		{
			return this.CustomizationSolverClass.method_0<GClass3675>(gesture.Id, this.CustomizationSolverClass.Dictionary_6);
		}

		// Token: 0x06012205 RID: 74245 RVA: 0x0023D1BC File Offset: 0x0023B3BC
		public bool method_1(GClass3675 gesture)
		{
			return gesture != null && gesture.Side.Contains(this.playerSide);
		}

		// Token: 0x0400EC13 RID: 60435
		public CustomizationSolverClass CustomizationSolverClass;

		// Token: 0x0400EC14 RID: 60436
		public EPlayerSide playerSide;
	}

	// Token: 0x02002921 RID: 10529
	[CompilerGenerated]
	public class Class1140
	{
		// Token: 0x06012207 RID: 74247 RVA: 0x0023D1DC File Offset: 0x0023B3DC
		public GClass3676 method_0(GClass1852 environmentUI)
		{
			return this.CustomizationSolverClass.method_0<GClass3676>(environmentUI.Id, this.CustomizationSolverClass.Dictionary_7);
		}

		// Token: 0x06012208 RID: 74248 RVA: 0x0023D1FA File Offset: 0x0023B3FA
		public bool method_1(GClass3676 environmentUI)
		{
			return environmentUI != null && environmentUI.Side.Contains(this.playerSide);
		}

		// Token: 0x0400EC15 RID: 60437
		public CustomizationSolverClass CustomizationSolverClass;

		// Token: 0x0400EC16 RID: 60438
		public EPlayerSide playerSide;
	}

	// Token: 0x02002922 RID: 10530
	[CompilerGenerated]
	public class Class1141
	{
		// Token: 0x0601220A RID: 74250 RVA: 0x0023D21A File Offset: 0x0023B41A
		public GClass3678 method_0(GClass1852 head)
		{
			return this.CustomizationSolverClass.method_0<GClass3678>(head.Id, this.CustomizationSolverClass.Dictionary_5);
		}

		// Token: 0x0601220B RID: 74251 RVA: 0x0023D238 File Offset: 0x0023B438
		public bool method_1(GClass3678 head)
		{
			return head != null && head.Side.Contains(this.playerSide);
		}

		// Token: 0x0400EC17 RID: 60439
		public CustomizationSolverClass CustomizationSolverClass;

		// Token: 0x0400EC18 RID: 60440
		public EPlayerSide playerSide;
	}

	// Token: 0x02002923 RID: 10531
	[CompilerGenerated]
	public class Class1142
	{
		// Token: 0x0601220D RID: 74253 RVA: 0x0023D258 File Offset: 0x0023B458
		public GClass3681 method_0(GClass1852 voice)
		{
			return this.CustomizationSolverClass.method_0<GClass3681>(voice.Id, this.CustomizationSolverClass.Dictionary_3);
		}

		// Token: 0x0601220E RID: 74254 RVA: 0x0023D276 File Offset: 0x0023B476
		public bool method_1(GClass3681 voice)
		{
			return voice != null && voice.Side.Contains(this.playerSide);
		}

		// Token: 0x0400EC19 RID: 60441
		public CustomizationSolverClass CustomizationSolverClass;

		// Token: 0x0400EC1A RID: 60442
		public EPlayerSide playerSide;
	}

	// Token: 0x02002924 RID: 10532
	[CompilerGenerated]
	public class Class1143
	{
		// Token: 0x06012210 RID: 74256 RVA: 0x0023D296 File Offset: 0x0023B496
		public bool method_0(GClass1852 customization)
		{
			return customization.Id == this.suiteId;
		}

		// Token: 0x0400EC1B RID: 60443
		public MongoID suiteId;
	}

	// Token: 0x02002925 RID: 10533
	[CompilerGenerated]
	public class Class1144
	{
		// Token: 0x06012212 RID: 74258 RVA: 0x0023D2B1 File Offset: 0x0023B4B1
		public bool method_0(GClass1852 x)
		{
			return x.Type == this.type;
		}

		// Token: 0x0400EC1C RID: 60444
		public ECustomizationType type;
	}
}
