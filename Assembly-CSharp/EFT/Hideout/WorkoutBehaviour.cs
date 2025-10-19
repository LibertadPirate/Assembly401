using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Communications;
using UI.Hideout;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001408 RID: 5128
	public class WorkoutBehaviour : GClass2447, GInterface256
	{
		// Token: 0x1700187D RID: 6269
		// (get) Token: 0x0600A492 RID: 42130 RVA: 0x001E53E0 File Offset: 0x001E35E0
		public Vector3 Vector3_0
		{
			get
			{
				return new Vector3(0f, -500f, 0f);
			}
		}

		// Token: 0x1700187E RID: 6270
		// (get) Token: 0x0600A493 RID: 42131 RVA: 0x001E53F6 File Offset: 0x001E35F6
		public bool Boolean_0
		{
			get
			{
				return this.HideoutPlayerOwner_0.HideoutPlayer.HealthController.IsBodyPartBroken(EBodyPart.LeftArm) || this.HideoutPlayerOwner_0.HideoutPlayer.HealthController.IsBodyPartBroken(EBodyPart.RightArm);
			}
		}

		// Token: 0x1700187F RID: 6271
		// (get) Token: 0x0600A494 RID: 42132 RVA: 0x001E5428 File Offset: 0x001E3628
		public bool Boolean_1
		{
			get
			{
				return this.QteHandleData_0.Requirements.All(new Func<Requirement, bool>(WorkoutBehaviour.Class1961.class1961_0.method_0));
			}
		}

		// Token: 0x0600A495 RID: 42133 RVA: 0x004EEAB0 File Offset: 0x004ECCB0
		public void StartQte(HideoutPlayerOwner owner, QteHandleData qteData)
		{
			this.HideoutPlayerOwner_0 = owner;
			this.HealthControllerClass = (this.HideoutPlayerOwner_0.HideoutPlayer.HealthController as HealthControllerClass);
			this.QteHandleData_0 = qteData;
			this.HideoutClass = Singleton<HideoutClass>.Instance;
			if (this.QteHandleData_0.Id.IsNullOrEmpty())
			{
				NotificationManagerClass.DisplayNotification(new GClass2551("Qte data is null or empty", ENotificationDurationType.Default, ENotificationIconType.Default, null));
				return;
			}
			this.method_12(qteData);
			if (this.Boolean_0)
			{
				NotificationManagerClass.DisplayNotification(new GClass2551("WorkoutBrokenArmBlockerMessage".Localized(null), ENotificationDurationType.Default, ENotificationIconType.Default, null));
				return;
			}
			if (this.HideoutPlayerOwner_0.IsGuest)
			{
				foreach (Requirement requirement in this.QteHandleData_0.Requirements)
				{
					HealthRequirement healthRequirement = requirement as HealthRequirement;
					if (healthRequirement != null)
					{
						healthRequirement.Test(this.HealthControllerClass);
					}
					BodyPartBuffRequirement bodyPartBuffRequirement = requirement as BodyPartBuffRequirement;
					if (bodyPartBuffRequirement != null)
					{
						bodyPartBuffRequirement.Test(this.HealthControllerClass);
					}
				}
			}
			if (!this.Boolean_1)
			{
				NotificationManagerClass.DisplayNotification(new GClass2551("WorkoutTiredBlockerMessage".Localized(null), ENotificationDurationType.Default, ENotificationIconType.Default, null));
				return;
			}
			this.HideoutPlayerOwner_0.SelectSpecialAreaAction(base.HideoutArea_0);
			if (!this.Qtecontroller_0)
			{
				this.Qtecontroller_0 = HideoutAreaQTEOverlay.QteController;
			}
			if (this.List_2 == null || this.List_2.Count == 0)
			{
				this.method_11();
			}
			this.method_13(qteData.QuickTimeEvents).HandleExceptions();
		}

		// Token: 0x0600A496 RID: 42134 RVA: 0x004EEC24 File Offset: 0x004ECE24
		public void method_11()
		{
			WorkoutBehaviour.Class1962 @class = new WorkoutBehaviour.Class1962();
			float num = this.HideoutPlayerOwner_0.HideoutPlayer.Skills.GetSkill(ESkillId.Strength).Current;
			@class.triggerLevel = ((num < 1000f) ? 0 : ((num < 2500f) ? 1000 : 2500));
			try
			{
				this.List_1 = this.QteHandleData_0.Props.Where(new Func<QteHandleData.PropsData, bool>(@class.method_0)).ToList<QteHandleData.PropsData>();
				this.List_2 = new List<Transform>
				{
					UnityEngine.Object.Instantiate<GameObject>(this.List_1[0].Prefab, Vector3.zero, Quaternion.identity).transform,
					UnityEngine.Object.Instantiate<GameObject>(this.List_1[1].Prefab, Vector3.zero, Quaternion.identity).transform
				};
			}
			catch (Exception value)
			{
				Console.WriteLine(value);
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("ChooseDumbbells() Error");
				stringBuilder.AppendLine("ChooseDumbbells() Error");
				stringBuilder.AppendLine(string.Format("propsData.Count: {0}", this.List_1.Count));
				for (int i = 0; i < this.List_1.Count; i++)
				{
					stringBuilder.AppendLine(string.Format("propsData[{0}].Prefab == {1}", i, this.List_1[i].Prefab));
				}
				Debug.LogError(stringBuilder);
				throw;
			}
		}

		// Token: 0x0600A497 RID: 42135 RVA: 0x004EEDA0 File Offset: 0x004ECFA0
		public void method_12(QteData qteData)
		{
			try
			{
				this.Float_0 = qteData.Results[QteData.EQteEffectType.SingleSuccessEffect].Energy;
				this.Float_2 = qteData.Results[QteData.EQteEffectType.SingleFailEffect].Energy;
				this.Float_1 = qteData.Results[QteData.EQteEffectType.SingleSuccessEffect].Hydration;
				this.Float_3 = qteData.Results[QteData.EQteEffectType.SingleFailEffect].Hydration;
			}
			catch (ArgumentOutOfRangeException value)
			{
				Console.WriteLine(value);
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine("ExtractQteData() fail.");
				stringBuilder.AppendLine(string.Format("QteData.Results.Count: {0}", qteData.Results.Count));
				foreach (KeyValuePair<QteData.EQteEffectType, QteResult> keyValuePair in qteData.Results)
				{
					stringBuilder.AppendLine(string.Format("Key: {0}. Value: {1}. QteEffects.Count: {2}. Hydration: {3}. Energy: {4}", new object[]
					{
						keyValuePair.Key,
						keyValuePair.Value,
						keyValuePair.Value.Effects.Length,
						keyValuePair.Value.Hydration,
						keyValuePair.Value.Hydration
					}));
				}
				Debug.LogError(stringBuilder);
				throw;
			}
		}

		// Token: 0x0600A498 RID: 42136 RVA: 0x004EEF08 File Offset: 0x004ED108
		public Task method_13(QuickTimeEvent[] quickTimeEvents)
		{
			WorkoutBehaviour.Struct656 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.workoutBehaviour_0 = this;
			@struct.quickTimeEvents = quickTimeEvents;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<WorkoutBehaviour.Struct656>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A499 RID: 42137 RVA: 0x004EEF54 File Offset: 0x004ED154
		public void method_14(bool succeed, GClass2458 qteResult)
		{
			this.HealthControllerClass.ChangeHydration(succeed ? this.Float_1 : this.Float_3);
			this.HealthControllerClass.ChangeEnergy(succeed ? this.Float_0 : this.Float_2);
			if (succeed)
			{
				this.method_18();
			}
			else
			{
				this.method_17(qteResult.ActionsFailed);
			}
			this.method_15(succeed);
		}

		// Token: 0x0600A49A RID: 42138 RVA: 0x004EEFB8 File Offset: 0x004ED1B8
		public void method_15(bool succeed)
		{
			int num = UnityEngine.Random.Range(1, 4);
			this.HideoutPlayerOwner_0.HideoutPlayer._animators[0].SetTrigger(succeed ? string.Format("good {0}", num) : string.Format("bad {0}", num));
		}

		// Token: 0x0600A49B RID: 42139 RVA: 0x004EF00C File Offset: 0x004ED20C
		public void method_16(string soundBank)
		{
			if (soundBank == "Breath")
			{
				this.HideoutPlayerOwner_0.HideoutPlayer.Say(EPhraseTrigger.OnBreath, true, 0f, ETagStatus.Healthy, 100, false);
				return;
			}
			if (soundBank == "Breath bad")
			{
				this.HideoutPlayerOwner_0.HideoutPlayer.Say(EPhraseTrigger.OnBreath, true, 0f, ETagStatus.Injured, 100, false);
				return;
			}
			SoundBank soundBank2;
			this.QteHandleData_0.Sounds.TryGetValue(soundBank, out soundBank2);
			if (!soundBank2)
			{
				return;
			}
			MonoBehaviourSingleton<BetterAudio>.Instance.PlayAtPoint(this.HideoutPlayerOwner_0.HideoutPlayer.Position, soundBank2, soundBank2.Rolloff, soundBank2.BaseVolume, -1f, EnvironmentType.Indoor, EOcclusionTest.None, true, false);
		}

		// Token: 0x0600A49C RID: 42140 RVA: 0x004EF0C4 File Offset: 0x004ED2C4
		public void method_17(int coef)
		{
			float level = (float)this.HideoutPlayerOwner_0.HideoutPlayer.Skills.Strength.Level;
			float num = this.HealthControllerClass.HasSevereMusclePainEffect() ? this.HealthControllerClass.GetSevereMusclePainSettings().TraumaChance : 0f;
			float chance = level / (float)10 + (float)(coef / 4) + num;
			if (Singleton<HideoutClass>.Instance.InQteRandomChance(chance))
			{
				this.HealthControllerClass.DoFracture(Singleton<HideoutClass>.Instance.InQteRandomChance(50f) ? EBodyPart.LeftArm : EBodyPart.RightArm, -1f);
				NotificationManagerClass.DisplayNotification(new GClass2551("arm broke".Localized(null), ENotificationDurationType.Default, ENotificationIconType.Default, null));
				if (this.QteHandleData_0.Results[QteData.EQteEffectType.SingleFailEffect].Effects.First(new Func<QteEffect, bool>(WorkoutBehaviour.Class1961.class1961_0.method_2)).Result == QteEffect.EQteResultType.Exit)
				{
					this.Qtecontroller_0.Stop();
				}
				this.HideoutPlayerOwner_0.HideoutPlayer.Say(EPhraseTrigger.OnBeingHurt, true, 0f, (ETagStatus)0, 100, false);
			}
		}

		// Token: 0x0600A49D RID: 42141 RVA: 0x004EF1DC File Offset: 0x004ED3DC
		public void method_18()
		{
			QteEffect[] array = this.QteHandleData_0.Results[QteData.EQteEffectType.SingleSuccessEffect].Effects.Where(new Func<QteEffect, bool>(this.method_21)).ToArray<QteEffect>();
			if (array.Length == 0)
			{
				return;
			}
			int num = (array.Length == 1) ? 0 : Singleton<HideoutClass>.Instance.QteRandomNext(0, array.Length);
			QteEffect qteEffect = array[num];
			SkillClass skill = this.HideoutPlayerOwner_0.HideoutPlayer.Skills.GetSkill(qteEffect.Skill);
			float num2 = this.HealthControllerClass.HasSevereMusclePainEffect() ? this.HealthControllerClass.GetSevereMusclePainSettings().GymEffectivity : (this.HealthControllerClass.HasMildMusclePainEffect() ? this.HealthControllerClass.GetMildMusclePainSettings().GymEffectivity : 0f);
			float num3 = 0f;
			foreach (QteEffect.SkillExperienceMultiplierData skillExperienceMultiplierData in qteEffect.SkillExpMultiplierData)
			{
				if (skill.Level >= skillExperienceMultiplierData.level)
				{
					num3 = skillExperienceMultiplierData.value;
				}
			}
			float fac = num3 - num3 * num2;
			float factorValue = this.HideoutPlayerOwner_0.HideoutPlayer.Skills.SkillProgress.Factor(fac, true).FactorValue;
			float num4 = (skill.Level >= 9) ? factorValue : skill.CalculateExpOnFirstLevels(factorValue);
			skill.SetCurrent(skill.Current + num4, true);
			skill.AddPointsEarnedForWorkout(num4);
			NotificationManagerClass.DisplayNotification(new GClass2551(string.Format("Skill '{0}' increased by {1}".Localized(null), skill.Id.ToString().Localized(null), Math.Round((double)factorValue, 2)), ENotificationDurationType.Default, ENotificationIconType.Default, null));
		}

		// Token: 0x0600A49E RID: 42142 RVA: 0x004EF388 File Offset: 0x004ED588
		public void method_19()
		{
			this.HideoutPlayerOwner_0.PrepareWorkout(this.QteHandleData_0.HideoutAnimatorController, this.QteHandleData_0.PlayerPosition, this.QteHandleData_0.PlayerRotation, this.List_2[0], this.List_2[1], this.List_1[0], this.List_1[1]);
			this.Qtecontroller_0.OnSingleQteFinished += this.method_14;
			GenericEventTranslator eventTranslator = this.HideoutPlayerOwner_0.HideoutPlayer.EventTranslator;
			eventTranslator.OnSoundBankPlay = (Action<string>)Delegate.Combine(eventTranslator.OnSoundBankPlay, new Action<string>(this.method_16));
		}

		// Token: 0x0600A49F RID: 42143 RVA: 0x004EF43C File Offset: 0x004ED63C
		public void method_20()
		{
			this.Qtecontroller_0.OnSingleQteFinished -= this.method_14;
			GenericEventTranslator eventTranslator = this.HideoutPlayerOwner_0.HideoutPlayer.EventTranslator;
			eventTranslator.OnSoundBankPlay = (Action<string>)Delegate.Remove(eventTranslator.OnSoundBankPlay, new Action<string>(this.method_16));
			this.List_2[0].SetParent(null);
			this.List_2[0].transform.position = this.Vector3_0;
			this.List_2[1].SetParent(null);
			this.List_2[1].transform.position = this.Vector3_0;
			this.HideoutPlayerOwner_0 = null;
			this.HealthControllerClass = null;
			this.QteHandleData_0 = null;
		}

		// Token: 0x0600A4A1 RID: 42145 RVA: 0x001E5498 File Offset: 0x001E3698
		[CompilerGenerated]
		public bool method_21(QteEffect effect)
		{
			return !this.HideoutPlayerOwner_0.Player.Skills.GetSkill(effect.Skill).IsEliteLevel;
		}

		// Token: 0x0400852B RID: 34091
		[NonSerialized]
		public const int Int_0 = 0;

		// Token: 0x0400852C RID: 34092
		[NonSerialized]
		public const int Int_1 = 1000;

		// Token: 0x0400852D RID: 34093
		[NonSerialized]
		public const int Int_2 = 2500;

		// Token: 0x0400852E RID: 34094
		[NonSerialized]
		public const int Int_3 = 1000;

		// Token: 0x0400852F RID: 34095
		[NonSerialized]
		public const int Int_4 = 2000;

		// Token: 0x04008530 RID: 34096
		[NonSerialized]
		public const int Int_5 = 500;

		// Token: 0x04008531 RID: 34097
		[NonSerialized]
		public const string String_0 = "WorkoutBrokenArmBlockerMessage";

		// Token: 0x04008532 RID: 34098
		[NonSerialized]
		public const string String_1 = "WorkoutTiredBlockerMessage";

		// Token: 0x04008533 RID: 34099
		[NonSerialized]
		public const string String_2 = "arm broke";

		// Token: 0x04008534 RID: 34100
		[NonSerialized]
		public HideoutPlayerOwner HideoutPlayerOwner_0;

		// Token: 0x04008535 RID: 34101
		[NonSerialized]
		public HealthControllerClass HealthControllerClass;

		// Token: 0x04008536 RID: 34102
		[NonSerialized]
		public float Float_0 = -2f;

		// Token: 0x04008537 RID: 34103
		[NonSerialized]
		public float Float_1 = -2f;

		// Token: 0x04008538 RID: 34104
		[NonSerialized]
		public float Float_2 = -4f;

		// Token: 0x04008539 RID: 34105
		[NonSerialized]
		public float Float_3 = -4f;

		// Token: 0x0400853A RID: 34106
		[NonSerialized]
		public QTEController Qtecontroller_0;

		// Token: 0x0400853B RID: 34107
		[NonSerialized]
		public QteHandleData QteHandleData_0;

		// Token: 0x0400853C RID: 34108
		[NonSerialized]
		public List<QteHandleData.PropsData> List_1;

		// Token: 0x0400853D RID: 34109
		[NonSerialized]
		public List<Transform> List_2 = new List<Transform>();

		// Token: 0x0400853E RID: 34110
		[NonSerialized]
		public HideoutClass HideoutClass;

		// Token: 0x02002DBE RID: 11710
		[CompilerGenerated]
		[Serializable]
		public class Class1961
		{
			// Token: 0x06013492 RID: 78994 RVA: 0x0024975D File Offset: 0x0024795D
			public bool method_0(Requirement requirement)
			{
				return requirement.Fulfilled;
			}

			// Token: 0x06013493 RID: 78995 RVA: 0x00249765 File Offset: 0x00247965
			public bool method_1(QteEffect x)
			{
				return x.Type == QteEffect.EQteRewardType.MusclePain;
			}

			// Token: 0x06013494 RID: 78996 RVA: 0x00249770 File Offset: 0x00247970
			public bool method_2(QteEffect x)
			{
				return x.Type == QteEffect.EQteRewardType.GymArmTrauma;
			}

			// Token: 0x0400FED7 RID: 65239
			public static readonly WorkoutBehaviour.Class1961 class1961_0 = new WorkoutBehaviour.Class1961();

			// Token: 0x0400FED8 RID: 65240
			public static Func<Requirement, bool> func_0;

			// Token: 0x0400FED9 RID: 65241
			public static Func<QteEffect, bool> func_1;

			// Token: 0x0400FEDA RID: 65242
			public static Func<QteEffect, bool> func_2;
		}

		// Token: 0x02002DBF RID: 11711
		[CompilerGenerated]
		public class Class1962
		{
			// Token: 0x06013496 RID: 78998 RVA: 0x006BD0B4 File Offset: 0x006BB2B4
			public bool method_0(QteHandleData.PropsData p)
			{
				QteHandleData.PropsVariantData propsVariantData = p as QteHandleData.PropsVariantData;
				return propsVariantData != null && propsVariantData.Trigger == this.triggerLevel;
			}

			// Token: 0x0400FEDB RID: 65243
			public int triggerLevel;
		}
	}
}
