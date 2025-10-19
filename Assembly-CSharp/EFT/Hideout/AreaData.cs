using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Cinemachine;
using Comfort.Common;
using Diz.Binding;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x0200140A RID: 5130
	public class AreaData : IDisposable
	{
		// Token: 0x17001880 RID: 6272
		// (get) Token: 0x0600A4A2 RID: 42146 RVA: 0x001E54BD File Offset: 0x001E36BD
		public AreaTemplate Template { get; }

		// Token: 0x17001881 RID: 6273
		// (get) Token: 0x0600A4A3 RID: 42147 RVA: 0x001E54C5 File Offset: 0x001E36C5
		// (set) Token: 0x0600A4A4 RID: 42148 RVA: 0x001E54CD File Offset: 0x001E36CD
		public Transform AreaIconPoint { get; set; }

		// Token: 0x17001882 RID: 6274
		// (get) Token: 0x0600A4A5 RID: 42149 RVA: 0x001E54D6 File Offset: 0x001E36D6
		// (set) Token: 0x0600A4A6 RID: 42150 RVA: 0x001E54DE File Offset: 0x001E36DE
		public CinemachineVirtualCamera AreaCamera { get; set; }

		// Token: 0x17001883 RID: 6275
		// (get) Token: 0x0600A4A7 RID: 42151 RVA: 0x001E54E7 File Offset: 0x001E36E7
		// (set) Token: 0x0600A4A8 RID: 42152 RVA: 0x001E54EF File Offset: 0x001E36EF
		public CinemachineVirtualCamera SpecialActionCamera { get; set; }

		// Token: 0x17001884 RID: 6276
		// (get) Token: 0x0600A4A9 RID: 42153 RVA: 0x001E54F8 File Offset: 0x001E36F8
		// (set) Token: 0x0600A4AA RID: 42154 RVA: 0x001E5500 File Offset: 0x001E3700
		public bool Selected { get; set; }

		// Token: 0x17001885 RID: 6277
		// (get) Token: 0x0600A4AB RID: 42155 RVA: 0x001E5509 File Offset: 0x001E3709
		// (set) Token: 0x0600A4AC RID: 42156 RVA: 0x001E5511 File Offset: 0x001E3711
		public bool IsActive { get; set; }

		// Token: 0x17001886 RID: 6278
		// (get) Token: 0x0600A4AD RID: 42157 RVA: 0x001E551A File Offset: 0x001E371A
		// (set) Token: 0x0600A4AE RID: 42158 RVA: 0x001E5522 File Offset: 0x001E3722
		public bool HasActiveProduction { get; set; }

		// Token: 0x17001887 RID: 6279
		// (get) Token: 0x0600A4AF RID: 42159 RVA: 0x001E552B File Offset: 0x001E372B
		// (set) Token: 0x0600A4B0 RID: 42160 RVA: 0x001E5533 File Offset: 0x001E3733
		public AreaData ParentAreaData { get; set; }

		// Token: 0x17001888 RID: 6280
		// (get) Token: 0x0600A4B1 RID: 42161 RVA: 0x001E553C File Offset: 0x001E373C
		public IReadOnlyList<AreaData> ChildAreasData
		{
			get
			{
				return this.ChildAreasData_1;
			}
		}

		// Token: 0x17001889 RID: 6281
		// (get) Token: 0x0600A4B2 RID: 42162 RVA: 0x001E5544 File Offset: 0x001E3744
		public Transform HighlightTransform
		{
			get
			{
				return this.HideoutArea.HighlightTransform;
			}
		}

		// Token: 0x1700188A RID: 6282
		// (get) Token: 0x0600A4B3 RID: 42163 RVA: 0x001E5551 File Offset: 0x001E3751
		public Color HighlightColor
		{
			get
			{
				return this.HideoutArea.HighlightColor;
			}
		}

		// Token: 0x1700188B RID: 6283
		// (get) Token: 0x0600A4B4 RID: 42164 RVA: 0x001E555E File Offset: 0x001E375E
		public Stage CurrentStage
		{
			get
			{
				return this.StageAt(this.CurrentLevel);
			}
		}

		// Token: 0x1700188C RID: 6284
		// (get) Token: 0x0600A4B5 RID: 42165 RVA: 0x001E556C File Offset: 0x001E376C
		public Stage NextStage
		{
			get
			{
				return this.StageAt(this.CurrentLevel + 1);
			}
		}

		// Token: 0x1700188D RID: 6285
		// (get) Token: 0x0600A4B6 RID: 42166 RVA: 0x001E557C File Offset: 0x001E377C
		public HideoutAreaStashController StashController
		{
			get
			{
				HideoutArea hideoutArea = this.HideoutArea;
				if (hideoutArea == null)
				{
					return null;
				}
				return hideoutArea.StashController;
			}
		}

		// Token: 0x1700188E RID: 6286
		// (get) Token: 0x0600A4B7 RID: 42167 RVA: 0x001E558F File Offset: 0x001E378F
		public bool IsVisible
		{
			get
			{
				return this.IsVisible_1;
			}
		}

		// Token: 0x1700188F RID: 6287
		// (get) Token: 0x0600A4B8 RID: 42168 RVA: 0x001E5597 File Offset: 0x001E3797
		// (set) Token: 0x0600A4B9 RID: 42169 RVA: 0x001E559F File Offset: 0x001E379F
		public int CurrentLevel
		{
			get
			{
				return this.CurrentLevel_1;
			}
			set
			{
				this.CurrentLevel_1 = value;
			}
		}

		// Token: 0x17001890 RID: 6288
		// (get) Token: 0x0600A4BA RID: 42170 RVA: 0x001E55A8 File Offset: 0x001E37A8
		// (set) Token: 0x0600A4BB RID: 42171 RVA: 0x001E55B0 File Offset: 0x001E37B0
		public EAreaStatus Status
		{
			get
			{
				return this.Status_1;
			}
			set
			{
				if (this.Status_1 == value)
				{
					return;
				}
				this.Status_1 = value;
				this.StatusUpdated.Invoke();
			}
		}

		// Token: 0x17001891 RID: 6289
		// (get) Token: 0x0600A4BC RID: 42172 RVA: 0x001E55CE File Offset: 0x001E37CE
		public bool IsInstalled
		{
			get
			{
				return this.Status == EAreaStatus.Upgrading || this.Status == EAreaStatus.LockedToUpgrade || this.Status == EAreaStatus.NoFutureUpgrades || this.Status == EAreaStatus.ReadyToUpgrade || this.Status == EAreaStatus.ReadyToInstallUpgrade;
			}
		}

		// Token: 0x17001892 RID: 6290
		// (get) Token: 0x0600A4BD RID: 42173 RVA: 0x001E5600 File Offset: 0x001E3800
		public bool ReadyForAction
		{
			get
			{
				return this.Status == EAreaStatus.ReadyToConstruct || this.Status == EAreaStatus.ReadyToUpgrade || this.Status == EAreaStatus.ReadyToInstallConstruct || this.Status == EAreaStatus.ReadyToInstallUpgrade;
			}
		}

		// Token: 0x17001893 RID: 6291
		// (get) Token: 0x0600A4BE RID: 42174 RVA: 0x001E5628 File Offset: 0x001E3828
		// (set) Token: 0x0600A4BF RID: 42175 RVA: 0x001E5630 File Offset: 0x001E3830
		public ELightStatus LightStatus
		{
			get
			{
				return this.LightStatus_1;
			}
			set
			{
				if (this.LightStatus_1 == value)
				{
					return;
				}
				this.LightStatus_1 = value;
				this.LightStatusChanged.Invoke(this.LightStatus_1);
			}
		}

		// Token: 0x17001894 RID: 6292
		// (get) Token: 0x0600A4C0 RID: 42176 RVA: 0x004EF504 File Offset: 0x004ED704
		public TimeSpan TimeSpan_0
		{
			get
			{
				if (!this.NextStage.ConstructionTime.IsActive)
				{
					return TimeSpan.Zero;
				}
				DateTime startTime = this.CurrentStage.StartTime;
				float data = this.NextStage.ConstructionTime.Data;
				DateTime utcNow = EFTDateTimeClass.UtcNow;
				return startTime.AddSeconds((double)data) - utcNow;
			}
		}

		// Token: 0x17001895 RID: 6293
		// (get) Token: 0x0600A4C1 RID: 42177 RVA: 0x004EF55C File Offset: 0x004ED75C
		public string TimeLeftFormatted
		{
			get
			{
				int num;
				int num2;
				int num3;
				this.TimeSpan_0.Deconstruct(out num, out num2, out num3);
				int num4 = num;
				int num5 = num2;
				int num6 = num3;
				return string.Format("{0:D2}:{1:D2}:{2:D2}", num4, num5, num6);
			}
		}

		// Token: 0x17001896 RID: 6294
		// (get) Token: 0x0600A4C2 RID: 42178 RVA: 0x004EF5A0 File Offset: 0x004ED7A0
		public ValueTuple<EButtonDisplayStatus, string> ActionButtonStatus
		{
			get
			{
				switch (this.Status)
				{
				case EAreaStatus.NotSet:
				case EAreaStatus.NoFutureUpgrades:
					return new ValueTuple<EButtonDisplayStatus, string>(EButtonDisplayStatus.Disabled, string.Empty);
				case EAreaStatus.LockedToConstruct:
					return new ValueTuple<EButtonDisplayStatus, string>(EButtonDisplayStatus.GrayedOut, "CONSTRUCT");
				case EAreaStatus.ReadyToConstruct:
					return new ValueTuple<EButtonDisplayStatus, string>(EButtonDisplayStatus.Enabled, "CONSTRUCT");
				case EAreaStatus.Constructing:
					return new ValueTuple<EButtonDisplayStatus, string>(EButtonDisplayStatus.GrayedOut, "CONSTRUCTING");
				case EAreaStatus.ReadyToInstallConstruct:
					return new ValueTuple<EButtonDisplayStatus, string>(EButtonDisplayStatus.Enabled, "INSTALL");
				case EAreaStatus.LockedToUpgrade:
					return new ValueTuple<EButtonDisplayStatus, string>(EButtonDisplayStatus.GrayedOut, "UPGRADE");
				case EAreaStatus.ReadyToUpgrade:
					return new ValueTuple<EButtonDisplayStatus, string>(EButtonDisplayStatus.Enabled, "UPGRADE");
				case EAreaStatus.Upgrading:
				case EAreaStatus.AutoUpgrading:
					return new ValueTuple<EButtonDisplayStatus, string>(EButtonDisplayStatus.GrayedOut, "UPGRADING");
				case EAreaStatus.ReadyToInstallUpgrade:
					return new ValueTuple<EButtonDisplayStatus, string>(EButtonDisplayStatus.Enabled, "INSTALL");
				default:
					throw new ArgumentOutOfRangeException();
				}
			}
		}

		// Token: 0x17001897 RID: 6295
		// (get) Token: 0x0600A4C3 RID: 42179 RVA: 0x001E5654 File Offset: 0x001E3854
		// (set) Token: 0x0600A4C4 RID: 42180 RVA: 0x001E565C File Offset: 0x001E385C
		public bool IsGuestData { get; set; }

		// Token: 0x0600A4C5 RID: 42181 RVA: 0x001E5665 File Offset: 0x001E3865
		public void SetProductionState(bool active)
		{
			if (this.HasActiveProduction == active)
			{
				return;
			}
			this.HasActiveProduction = active;
			this.ProductionStateChanged.Invoke(this.HasActiveProduction);
		}

		// Token: 0x17001898 RID: 6296
		// (get) Token: 0x0600A4C6 RID: 42182 RVA: 0x004EF658 File Offset: 0x004ED858
		public bool DisplayOutOfFuelIcon
		{
			get
			{
				if (!this.Template.NeedsFuel)
				{
					return false;
				}
				if (this.CurrentStage.Production.IsActive && this.Template.Type != EAreaType.ScavCase)
				{
					return true;
				}
				if (this.CurrentStage.FuelSupply.IsActive)
				{
					return true;
				}
				EAreaType type = this.Template.Type;
				if (type != EAreaType.Generator && type != EAreaType.Illumination)
				{
					if (type != EAreaType.RestSpace)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x17001899 RID: 6297
		// (get) Token: 0x0600A4C7 RID: 42183 RVA: 0x001E5689 File Offset: 0x001E3889
		public bool DisplayInterface
		{
			get
			{
				return this.CurrentStage.DisplayInterface;
			}
		}

		// Token: 0x1700189A RID: 6298
		// (get) Token: 0x0600A4C8 RID: 42184 RVA: 0x001E5696 File Offset: 0x001E3896
		public bool DisplayLevel
		{
			get
			{
				return this.Template.DisplayLevel;
			}
		}

		// Token: 0x1700189B RID: 6299
		// (get) Token: 0x0600A4C9 RID: 42185 RVA: 0x001E56A3 File Offset: 0x001E38A3
		public bool DisplayNotification
		{
			get
			{
				Stage nextStage = this.NextStage;
				return nextStage == null || !nextStage.AutoUpgrade;
			}
		}

		// Token: 0x1700189C RID: 6300
		// (get) Token: 0x0600A4CA RID: 42186 RVA: 0x001E56B9 File Offset: 0x001E38B9
		public RelatedRequirements Requirements
		{
			get
			{
				return this.Template.Requirements;
			}
		}

		// Token: 0x1700189D RID: 6301
		// (get) Token: 0x0600A4CB RID: 42187 RVA: 0x001E56C6 File Offset: 0x001E38C6
		public bool Enabled
		{
			get
			{
				return this.Template.Enabled;
			}
		}

		// Token: 0x1700189E RID: 6302
		// (get) Token: 0x0600A4CC RID: 42188 RVA: 0x001E56D3 File Offset: 0x001E38D3
		public string ParentAreaId
		{
			get
			{
				return this.Template.ParentAreaId;
			}
		}

		// Token: 0x0600A4CD RID: 42189 RVA: 0x004EF6CC File Offset: 0x004ED8CC
		public AreaData(AreaTemplate template)
		{
			template.Init();
			this.Template = template;
			this.IsVisible_1 = true;
		}

		// Token: 0x0600A4CE RID: 42190 RVA: 0x001E56E0 File Offset: 0x001E38E0
		public void InitArea(HideoutArea area)
		{
			this.HideoutArea = area;
			this.AreaIconPoint = area.AreaIconPoint;
			this.AreaCamera = area.AreaCamera;
			this.SpecialActionCamera = area.SpecialActionCamera;
		}

		// Token: 0x0600A4CF RID: 42191 RVA: 0x004EF78C File Offset: 0x004ED98C
		public Stage StageAt(int level)
		{
			Stage result;
			if (!this.Template.Stages.TryGetValue(level, out result))
			{
				result = new Stage();
			}
			return result;
		}

		// Token: 0x0600A4D0 RID: 42192 RVA: 0x004EF7B8 File Offset: 0x004ED9B8
		public void InitProfileData(GClass2204 areaInfo, InventoryController inventoryController, ISession session, bool silent = false)
		{
			this.IsActive = areaInfo.Active;
			this.method_4(areaInfo.Level, silent);
			if (areaInfo.Constructing)
			{
				this.method_0(areaInfo.CompleteTime.GetValueOrDefault(), this.CurrentStage.Waiting).HandleExceptions();
			}
			this.Template.AreaBehaviour.Init(this, areaInfo, inventoryController, session);
		}

		// Token: 0x0600A4D1 RID: 42193 RVA: 0x001E570D File Offset: 0x001E390D
		public void ReleaseSubscriptions()
		{
			this.Template.AreaBehaviour.ReleaseSubscriptions();
		}

		// Token: 0x0600A4D2 RID: 42194 RVA: 0x004EF81C File Offset: 0x004EDA1C
		public Task method_0(int timestamp, bool alreadyUnderConstructing)
		{
			AreaData.Struct657 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.areaData_0 = this;
			@struct.timestamp = timestamp;
			@struct.alreadyUnderConstructing = alreadyUnderConstructing;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<AreaData.Struct657>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A4D3 RID: 42195 RVA: 0x004EF870 File Offset: 0x004EDA70
		public Task UpgradeAction()
		{
			AreaData.Struct659 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.areaData_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<AreaData.Struct659>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A4D4 RID: 42196 RVA: 0x004EF8B4 File Offset: 0x004EDAB4
		public void TryContinueWaitUpgrade()
		{
			if (this.TimeSpan_0.TotalSeconds > 0.0)
			{
				this.method_1((float)this.TimeSpan_0.TotalSeconds, this.CompositeDisposable.CancellationToken).HandleExceptions();
			}
		}

		// Token: 0x0600A4D5 RID: 42197 RVA: 0x004EF900 File Offset: 0x004EDB00
		public Task method_1(float waitingTime, CancellationToken cancellationToken)
		{
			AreaData.Struct660 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.areaData_0 = this;
			@struct.waitingTime = waitingTime;
			@struct.cancellationToken = cancellationToken;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<AreaData.Struct660>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A4D6 RID: 42198 RVA: 0x004EF954 File Offset: 0x004EDB54
		public Task method_2()
		{
			AreaData.Struct658 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.areaData_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<AreaData.Struct658>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A4D7 RID: 42199 RVA: 0x004EF998 File Offset: 0x004EDB98
		public void method_3(bool silent = false)
		{
			int num = this.CurrentLevel + 1;
			if (num > this.Template.MaxLevel)
			{
				Debug.LogErrorFormat(string.Format("Can't upgrade to level [{0}], {1}. Max level has been reached.", num, this.Template.Name), Array.Empty<object>());
				return;
			}
			this.CurrentStage.ActionReady = false;
			this.method_4(num, silent);
		}

		// Token: 0x0600A4D8 RID: 42200 RVA: 0x001E571F File Offset: 0x001E391F
		public void method_4(int level, bool silent = false)
		{
			this.CurrentLevel = level;
			this.RecalculateAreas.Invoke();
			this.AreaUpgraded.Invoke();
			this.DecideStatus(level);
			this.LevelUpdated.Invoke(silent);
			this.method_5(silent);
		}

		// Token: 0x0600A4D9 RID: 42201 RVA: 0x001E5758 File Offset: 0x001E3958
		public void SetCurrentLevelDumb(int level, bool silent = false)
		{
			this.CurrentLevel = level;
			this.LevelUpdated.Invoke(silent);
			this.method_5(silent);
		}

		// Token: 0x0600A4DA RID: 42202 RVA: 0x004EF9F8 File Offset: 0x004EDBF8
		public void method_5(bool silent)
		{
			foreach (AreaData areaData in this.ChildAreasData)
			{
				areaData.method_3(silent);
			}
		}

		// Token: 0x0600A4DB RID: 42203 RVA: 0x004EFA44 File Offset: 0x004EDC44
		public void SetProductionSchemes(IEnumerable<ProductionBuildAbstractClass> productionSchemes, InfoClass profileInfo)
		{
			AreaData.Class1964 @class = new AreaData.Class1964();
			@class.profileInfo = profileInfo;
			if (productionSchemes.IsNullOrEmpty<ProductionBuildAbstractClass>())
			{
				return;
			}
			@class.areaType = this.Template.Type;
			using (Dictionary<int, Stage>.Enumerator enumerator = this.Template.Stages.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					AreaData.Class1965 class2 = new AreaData.Class1965();
					class2.class1964_0 = @class;
					KeyValuePair<int, Stage> keyValuePair = enumerator.Current;
					int level;
					Stage stage;
					keyValuePair.Deconstruct(out level, out stage);
					class2.level = level;
					Stage stage2 = stage;
					if (stage2.Production == null)
					{
						stage2.Production = new RelatedProduction();
					}
					IEnumerable<ProductionBuildAbstractClass> source = productionSchemes.Where(new Func<ProductionBuildAbstractClass, bool>(class2.method_0));
					stage2.Production.Data = source.Where(new Func<ProductionBuildAbstractClass, bool>(AreaData.Class1963.class1963_0.method_0)).ToArray<ProductionBuildAbstractClass>();
					Stage stage3 = stage2;
					RelatedProduction relatedProduction = new RelatedProduction(EPanelType.Decryption);
					relatedProduction.Data = source.Where(new Func<ProductionBuildAbstractClass, bool>(AreaData.Class1963.class1963_0.method_1)).ToArray<ProductionBuildAbstractClass>();
					stage3.Decryption = relatedProduction;
				}
			}
		}

		// Token: 0x0600A4DC RID: 42204 RVA: 0x004EFB84 File Offset: 0x004EDD84
		public void DecideStatus(int levelToSet)
		{
			if (this.CurrentStage.ActionReady || this.CurrentStage.Waiting)
			{
				return;
			}
			if (this.CurrentStage.ActionGoing)
			{
				if (this.CurrentStage.StartTime.AddSeconds((double)this.NextStage.ConstructionTime.Data) > EFTDateTimeClass.UtcNow)
				{
					return;
				}
				if (this.Status == EAreaStatus.Upgrading || this.Status == EAreaStatus.AutoUpgrading || this.Status == EAreaStatus.Constructing)
				{
					this.Status = ((this.Status == EAreaStatus.Upgrading || this.Status == EAreaStatus.AutoUpgrading) ? EAreaStatus.ReadyToInstallUpgrade : EAreaStatus.ReadyToInstallConstruct);
					this.CurrentStage.ActionReady = true;
					if (this.NextStage.ConstructionTime.Data < 1E-45f || this.NextStage.AutoUpgrade)
					{
						if (!this.CompleteActionSentToBackend)
						{
							Singleton<HideoutClass>.Instance.CompleteUpgradeZone(this.Template.Type).HandleExceptions();
						}
						this.method_3(false);
					}
					if (this.NextStage.AutoUpgrade)
					{
						this.method_2().HandleExceptions();
					}
				}
				return;
			}
			else if (levelToSet <= 0)
			{
				if (!this.method_6(1))
				{
					this.Status = EAreaStatus.LockedToConstruct;
					return;
				}
				if (this.Status == EAreaStatus.ReadyToInstallConstruct)
				{
					return;
				}
				this.Status = EAreaStatus.ReadyToConstruct;
				return;
			}
			else
			{
				if (!this.method_7(this.NextStage))
				{
					this.Status = EAreaStatus.LockedToUpgrade;
					return;
				}
				if (levelToSet >= this.Template.MaxLevel)
				{
					this.Status = EAreaStatus.NoFutureUpgrades;
					return;
				}
				this.Status = EAreaStatus.ReadyToUpgrade;
				return;
			}
		}

		// Token: 0x0600A4DD RID: 42205 RVA: 0x001E5774 File Offset: 0x001E3974
		public bool method_6(int level)
		{
			return this.method_7(this.StageAt(level));
		}

		// Token: 0x0600A4DE RID: 42206 RVA: 0x004EFCFC File Offset: 0x004EDEFC
		public bool method_7(Stage stage)
		{
			RelatedRequirements requirements = stage.Requirements;
			if (requirements == null)
			{
				return true;
			}
			if (!requirements.Any<Requirement>())
			{
				return true;
			}
			return requirements.All(new Func<Requirement, bool>(AreaData.Class1963.class1963_0.method_2));
		}

		// Token: 0x0600A4DF RID: 42207 RVA: 0x001E5783 File Offset: 0x001E3983
		public void Hover(bool value)
		{
			this.OnHover.Invoke(value);
		}

		// Token: 0x0600A4E0 RID: 42208 RVA: 0x001E5791 File Offset: 0x001E3991
		public override string ToString()
		{
			return string.Format("Name: {0}, current level: {1}", this.Template.Name, this.CurrentLevel);
		}

		// Token: 0x0600A4E1 RID: 42209 RVA: 0x004EFD44 File Offset: 0x004EDF44
		public void SetSelectedStatus(bool isSelected)
		{
			if (!this.Enabled)
			{
				return;
			}
			if (!isSelected)
			{
				this.AreaCamera.Priority = 0;
				if (this.SpecialActionCamera != null)
				{
					this.SpecialActionCamera.Priority = 0;
				}
			}
			else
			{
				this.AreaCamera.Priority = 100;
			}
			this.Selected = isSelected;
			this.Hover(false);
			this.OnSelected.Invoke(isSelected);
		}

		// Token: 0x0600A4E2 RID: 42210 RVA: 0x001E57B3 File Offset: 0x001E39B3
		public void SetProducedItemsHandler(GClass2431 producer, Item[] items, GClass2438 _)
		{
			if (this.HideoutArea != null && items != null)
			{
				this.HideoutArea.SpawnProducedItems(items).HandleExceptions();
			}
		}

		// Token: 0x0600A4E3 RID: 42211 RVA: 0x001E57D7 File Offset: 0x001E39D7
		public void GetProducedItemsHandler(IEnumerable<Item> items)
		{
			if (this.HideoutArea != null && items != null)
			{
				this.HideoutArea.RemoveProducedItems(items);
			}
		}

		// Token: 0x0600A4E4 RID: 42212 RVA: 0x001E57F6 File Offset: 0x001E39F6
		public void AttachVideoCard(int count)
		{
			if (this.HideoutArea != null)
			{
				this.HideoutArea.AttachVideocard(count);
			}
		}

		// Token: 0x0600A4E5 RID: 42213 RVA: 0x001E5812 File Offset: 0x001E3A12
		public void DetachVideoCard()
		{
			if (this.HideoutArea != null)
			{
				this.HideoutArea.DetachVideocard();
			}
		}

		// Token: 0x0600A4E6 RID: 42214 RVA: 0x001E582D File Offset: 0x001E3A2D
		public void SetImprovements()
		{
			this.ImprovementsUpdated.Invoke();
		}

		// Token: 0x0600A4E7 RID: 42215 RVA: 0x004EFDAC File Offset: 0x004EDFAC
		public void CheckVisibility()
		{
			bool flag = this.Requirements.All(new Func<Requirement, bool>(AreaData.Class1963.class1963_0.method_3));
			if (this.IsVisible_1 != flag)
			{
				this.IsVisible_1 = flag;
				BindableEvent statusUpdated = this.StatusUpdated;
				if (statusUpdated != null)
				{
					statusUpdated.Invoke();
				}
				OnEventClass<bool> visibilityChanged = this.VisibilityChanged;
				if (visibilityChanged == null)
				{
					return;
				}
				visibilityChanged.Invoke(flag);
			}
		}

		// Token: 0x0600A4E8 RID: 42216 RVA: 0x001E583A File Offset: 0x001E3A3A
		public void AddChildArea(AreaData areaData)
		{
			this.ChildAreasData_1.Add(areaData);
			areaData.ParentAreaData = this;
		}

		// Token: 0x0600A4E9 RID: 42217 RVA: 0x001E584F File Offset: 0x001E3A4F
		public void SetAreaStash(CompoundItem stash, Dictionary<string, MongoID> mannequinPoses)
		{
			if (this.HideoutArea != null)
			{
				this.HideoutArea.StashController.SetStash(stash);
				this.HideoutArea.StashController.SetMannequinPoses(mannequinPoses);
			}
		}

		// Token: 0x0600A4EA RID: 42218 RVA: 0x004EFE18 File Offset: 0x004EE018
		public void SetDataOwner(bool isGuest)
		{
			this.IsGuestData = isGuest;
			foreach (AreaData areaData in this.ChildAreasData)
			{
				areaData.SetDataOwner(this.IsGuestData);
			}
		}

		// Token: 0x0600A4EB RID: 42219 RVA: 0x001E5881 File Offset: 0x001E3A81
		public void Dispose()
		{
			CompositeDisposableClass compositeDisposable = this.CompositeDisposable;
			if (compositeDisposable != null)
			{
				compositeDisposable.Dispose();
			}
			AreaData parentAreaData = this.ParentAreaData;
			if (parentAreaData == null)
			{
				return;
			}
			parentAreaData.Dispose();
		}

		// Token: 0x0400854B RID: 34123
		[NonSerialized]
		public const string CONSTRUCT_LABEL = "CONSTRUCT";

		// Token: 0x0400854C RID: 34124
		[NonSerialized]
		public const string CONSTRUCTING_LABEL = "CONSTRUCTING";

		// Token: 0x0400854D RID: 34125
		[NonSerialized]
		public const string INSTALL_LABEL = "INSTALL";

		// Token: 0x0400854E RID: 34126
		[NonSerialized]
		public const string UPGRADE_LABEL = "UPGRADE";

		// Token: 0x0400854F RID: 34127
		[NonSerialized]
		public const string UPGRADING_LABEL = "UPGRADING";

		// Token: 0x04008550 RID: 34128
		[NonSerialized]
		public const int AREA_CAMERA_PRIORITY = 100;

		// Token: 0x04008559 RID: 34137
		public readonly OnEventClass<bool> LevelUpdated = new OnEventClass<bool>();

		// Token: 0x0400855A RID: 34138
		public readonly BindableEvent StatusUpdated = new BindableEvent();

		// Token: 0x0400855B RID: 34139
		public readonly BindableEvent AreaUpgraded = new BindableEvent();

		// Token: 0x0400855C RID: 34140
		public readonly BindableEvent RecalculateAreas = new BindableEvent();

		// Token: 0x0400855D RID: 34141
		public readonly OnEventClass<ELightStatus> LightStatusChanged = new OnEventClass<ELightStatus>();

		// Token: 0x0400855E RID: 34142
		public readonly OnEventClass<bool> ProductionStateChanged = new OnEventClass<bool>();

		// Token: 0x0400855F RID: 34143
		public readonly BindableEvent ImprovementsUpdated = new BindableEvent();

		// Token: 0x04008560 RID: 34144
		public readonly OnEventClass<bool> OnHover = new OnEventClass<bool>();

		// Token: 0x04008561 RID: 34145
		public readonly OnEventClass<bool> OnSelected = new OnEventClass<bool>();

		// Token: 0x04008562 RID: 34146
		public readonly BindableEvent IconStatusUpdated = new BindableEvent();

		// Token: 0x04008563 RID: 34147
		public readonly OnEventClass<bool> VisibilityChanged = new OnEventClass<bool>();

		// Token: 0x04008564 RID: 34148
		[NonSerialized]
		public HideoutArea HideoutArea;

		// Token: 0x04008565 RID: 34149
		[NonSerialized]
		public int ActionGoingStatus;

		// Token: 0x04008566 RID: 34150
		[NonSerialized]
		public bool IsVisible_1 = true;

		// Token: 0x04008567 RID: 34151
		[NonSerialized]
		public int CurrentLevel_1;

		// Token: 0x04008568 RID: 34152
		[NonSerialized]
		public List<AreaData> ChildAreasData_1 = new List<AreaData>();

		// Token: 0x04008569 RID: 34153
		[NonSerialized]
		public bool CompleteActionSentToBackend;

		// Token: 0x0400856A RID: 34154
		[NonSerialized]
		public CompositeDisposableClass CompositeDisposable = new CompositeDisposableClass();

		// Token: 0x0400856B RID: 34155
		[NonSerialized]
		public EAreaStatus Status_1;

		// Token: 0x0400856C RID: 34156
		[NonSerialized]
		public ELightStatus LightStatus_1;

		// Token: 0x02002DC1 RID: 11713
		[CompilerGenerated]
		[Serializable]
		public class Class1963
		{
			// Token: 0x0601349B RID: 79003 RVA: 0x002497A5 File Offset: 0x002479A5
			public bool method_0(ProductionBuildAbstractClass scheme)
			{
				return !scheme.isCodeProduction;
			}

			// Token: 0x0601349C RID: 79004 RVA: 0x002497B0 File Offset: 0x002479B0
			public bool method_1(ProductionBuildAbstractClass scheme)
			{
				return scheme.isCodeProduction;
			}

			// Token: 0x0601349D RID: 79005 RVA: 0x002497B8 File Offset: 0x002479B8
			public bool method_2(Requirement requirement)
			{
				return requirement.Fulfilled;
			}

			// Token: 0x0601349E RID: 79006 RVA: 0x002497C0 File Offset: 0x002479C0
			public bool method_3(Requirement requirement)
			{
				return requirement.Fulfilled;
			}

			// Token: 0x0400FEE3 RID: 65251
			public static readonly AreaData.Class1963 class1963_0 = new AreaData.Class1963();

			// Token: 0x0400FEE4 RID: 65252
			public static Func<ProductionBuildAbstractClass, bool> func_0;

			// Token: 0x0400FEE5 RID: 65253
			public static Func<ProductionBuildAbstractClass, bool> func_1;

			// Token: 0x0400FEE6 RID: 65254
			public static Func<Requirement, bool> func_2;

			// Token: 0x0400FEE7 RID: 65255
			public static Func<Requirement, bool> func_3;
		}

		// Token: 0x02002DC2 RID: 11714
		[CompilerGenerated]
		public class Class1964
		{
			// Token: 0x0400FEE8 RID: 65256
			public EAreaType areaType;

			// Token: 0x0400FEE9 RID: 65257
			public InfoClass profileInfo;
		}

		// Token: 0x02002DC3 RID: 11715
		[CompilerGenerated]
		public class Class1965
		{
			// Token: 0x060134A1 RID: 79009 RVA: 0x006BD3C8 File Offset: 0x006BB5C8
			public bool method_0(ProductionBuildAbstractClass scheme)
			{
				IEnumerable<Requirement> requirements = scheme.requirements;
				Func<Requirement, bool> predicate;
				if ((predicate = this.func_0) == null)
				{
					predicate = (this.func_0 = new Func<Requirement, bool>(this.method_1));
				}
				return !requirements.Any(predicate);
			}

			// Token: 0x060134A2 RID: 79010 RVA: 0x006BD404 File Offset: 0x006BB604
			public bool method_1(Requirement requirement)
			{
				AreaRequirement areaRequirement = requirement as AreaRequirement;
				if (areaRequirement != null && areaRequirement.AreaType == this.class1964_0.areaType && areaRequirement.RequiredLevel > this.level)
				{
					return true;
				}
				GameVersionRequirement gameVersionRequirement = requirement as GameVersionRequirement;
				return gameVersionRequirement != null && !gameVersionRequirement.GameVersions.Contains(this.class1964_0.profileInfo.GameVersion);
			}

			// Token: 0x0400FEEA RID: 65258
			public int level;

			// Token: 0x0400FEEB RID: 65259
			public AreaData.Class1964 class1964_0;

			// Token: 0x0400FEEC RID: 65260
			public Func<Requirement, bool> func_0;
		}
	}
}
