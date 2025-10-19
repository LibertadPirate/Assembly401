using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using EFT.Interactive;
using EFT.Utilities;
using EFT.Visual;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001399 RID: 5017
	public class MultiObjectAmbiance : InteractiveAmbianceObject<MultiObjectAmbiance.AmbianceAffectedObjects>
	{
		// Token: 0x0600A043 RID: 41027 RVA: 0x004E1288 File Offset: 0x004DF488
		public override Task<bool> PerformInteraction(ELightStatus status)
		{
			MultiObjectAmbiance.Struct609 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.multiObjectAmbiance_0 = this;
			@struct.status = status;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<MultiObjectAmbiance.Struct609>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A044 RID: 41028 RVA: 0x004E12D4 File Offset: 0x004DF4D4
		public void OnDestroy()
		{
			foreach (KeyValuePair<ELightStatus, Pattern<MultiObjectAmbiance.AmbianceAffectedObjects>> keyValuePair in this.Patterns)
			{
				ELightStatus elightStatus;
				Pattern<MultiObjectAmbiance.AmbianceAffectedObjects> pattern;
				keyValuePair.Deconstruct(out elightStatus, out pattern);
				pattern.Value.Destroy();
			}
		}

		// Token: 0x0600A045 RID: 41029 RVA: 0x004E1338 File Offset: 0x004DF538
		public override void OnDisable()
		{
			base.OnDisable();
			foreach (KeyValuePair<ELightStatus, Pattern<MultiObjectAmbiance.AmbianceAffectedObjects>> keyValuePair in this.Patterns)
			{
				ELightStatus elightStatus;
				Pattern<MultiObjectAmbiance.AmbianceAffectedObjects> pattern;
				keyValuePair.Deconstruct(out elightStatus, out pattern);
				pattern.Value.Disable();
			}
		}

		// Token: 0x0600A047 RID: 41031 RVA: 0x001E28BC File Offset: 0x001E0ABC
		[CompilerGenerated]
		[DebuggerHidden]
		public Task<bool> method_1(ELightStatus status)
		{
			return base.PerformInteraction(status);
		}

		// Token: 0x02002D36 RID: 11574
		[Serializable]
		public class AmbianceAffectedObjects
		{
			// Token: 0x060132EE RID: 78574 RVA: 0x006B7C0C File Offset: 0x006B5E0C
			public void PerformTransition()
			{
				this.GetTime(true);
				if (this.ControlledObjects.Count == 0)
				{
					return;
				}
				this.ControlledObjects[0].MainObject = true;
				foreach (GClass2415 gclass in this.ControlledObjects)
				{
					gclass.Parent = this;
					gclass.PerformTransition();
				}
			}

			// Token: 0x060132EF RID: 78575 RVA: 0x006B7C8C File Offset: 0x006B5E8C
			public float GetTime(bool update)
			{
				if (!update)
				{
					return this.CurrentTransitionTime;
				}
				this.CurrentTransitionTime = UnityEngine.Random.Range(this.TransitionTime - this.RandomRange / 2f, this.TransitionTime + this.RandomRange / 2f);
				if (this.CurrentTransitionTime < 0f)
				{
					this.CurrentTransitionTime = 0f;
				}
				return this.CurrentTransitionTime;
			}

			// Token: 0x060132F0 RID: 78576 RVA: 0x006B7CF4 File Offset: 0x006B5EF4
			public void Disable()
			{
				foreach (GClass2415 gclass in this.ControlledObjects)
				{
					gclass.Disable();
				}
			}

			// Token: 0x060132F1 RID: 78577 RVA: 0x006B7D48 File Offset: 0x006B5F48
			public void Destroy()
			{
				foreach (GClass2415 gclass in this.ControlledObjects)
				{
					gclass.Destroy();
				}
			}

			// Token: 0x0400FCD9 RID: 64729
			public List<GClass2415> ControlledObjects = new List<GClass2415>();

			// Token: 0x0400FCDA RID: 64730
			public float TransitionTime;

			// Token: 0x0400FCDB RID: 64731
			public float RandomRange;

			// Token: 0x0400FCDC RID: 64732
			public Ease TransitionType = Ease.OutQuad;

			// Token: 0x0400FCDD RID: 64733
			[NonSerialized]
			public float CurrentTransitionTime;
		}

		// Token: 0x02002D37 RID: 11575
		[Serializable]
		public abstract class AnimatedAmbianceAffectedObject : GClass2415
		{
			// Token: 0x17003096 RID: 12438
			// (get) Token: 0x060132F3 RID: 78579 RVA: 0x006B7D9C File Offset: 0x006B5F9C
			// (set) Token: 0x060132F4 RID: 78580 RVA: 0x0024844D File Offset: 0x0024664D
			public string PropertyId
			{
				get
				{
					string result;
					if ((result = this.PropertyId_1) == null)
					{
						result = (this.PropertyId_1 = base.GetType().Name);
					}
					return result;
				}
				set
				{
					this.PropertyId_1 = value;
				}
			}

			// Token: 0x060132F5 RID: 78581 RVA: 0x00248456 File Offset: 0x00246656
			public string GetObjectId(UnityEngine.Object obj, string propertyId = null)
			{
				return string.Format("{0}{1}", obj.GetInstanceID(), propertyId ?? this.PropertyId);
			}

			// Token: 0x060132F6 RID: 78582 RVA: 0x00248478 File Offset: 0x00246678
			public AnimatedAmbianceAffectedObject()
			{
			}

			// Token: 0x0400FCDE RID: 64734
			[NonSerialized]
			public string TweenId;

			// Token: 0x0400FCDF RID: 64735
			[NonSerialized]
			public string PropertyId_1;
		}

		// Token: 0x02002D38 RID: 11576
		[Serializable]
		public abstract class LoopedAmbianceAffectedObject<TUnityObject, TLoopedAmbiance> : MultiObjectAmbiance.AnimatedAmbianceAffectedObject where TUnityObject : UnityEngine.Object where TLoopedAmbiance : MultiObjectAmbiance.LoopedAmbianceAffectedObject<TUnityObject, TLoopedAmbiance>
		{
			// Token: 0x060132F7 RID: 78583 RVA: 0x006B7DC8 File Offset: 0x006B5FC8
			public void LoopTween(Tween tween, TUnityObject target, string propertyName = null, params Tween[] extraTweens)
			{
				if (this.TweenId == null)
				{
					this.TweenId = base.GetObjectId(target, propertyName);
				}
				DOTween.Kill(this.TweenId, false);
				if (extraTweens != null)
				{
					foreach (Tween tween2 in extraTweens)
					{
						if (tween2 != null)
						{
							tween2.stringId = this.TweenId;
						}
					}
				}
				if (tween != null)
				{
					tween.stringId = this.TweenId;
				}
				this.InitTween(tween);
				if (this.Loop && this.LoopEffect != null)
				{
					this.LoopEffect.Loop = true;
					this.LoopEffect.AffectedObject = this.AffectedObject;
					this.LoopEffect.LoopEffect = (this as TLoopedAmbiance);
					this.LoopEffect.Parent = base.Parent;
					this.InitLoopEffect();
					if (tween != null)
					{
						tween.onComplete = new TweenCallback(this.method_1);
						return;
					}
					this.LoopEffect.PerformTransition();
				}
			}

			// Token: 0x060132F8 RID: 78584 RVA: 0x00248480 File Offset: 0x00246680
			public override void Disable()
			{
				if (this.TweenId != null)
				{
					DOTween.Complete(this.TweenId, false);
				}
				if (!this._secondaryAction)
				{
					TLoopedAmbiance tloopedAmbiance = this.LoopEffect;
					if (tloopedAmbiance == null)
					{
						return;
					}
					tloopedAmbiance.Disable();
				}
			}

			// Token: 0x060132F9 RID: 78585 RVA: 0x002484B4 File Offset: 0x002466B4
			public override void Destroy()
			{
				if (this.TweenId != null)
				{
					DOTween.Kill(this.TweenId, false);
				}
				if (!this._secondaryAction)
				{
					TLoopedAmbiance tloopedAmbiance = this.LoopEffect;
					if (tloopedAmbiance == null)
					{
						return;
					}
					tloopedAmbiance.Destroy();
				}
			}

			// Token: 0x060132FA RID: 78586 RVA: 0x002484E8 File Offset: 0x002466E8
			public virtual void InitTween(Tween tween)
			{
			}

			// Token: 0x060132FB RID: 78587 RVA: 0x002484EA File Offset: 0x002466EA
			public virtual void InitLoopEffect()
			{
			}

			// Token: 0x060132FC RID: 78588 RVA: 0x006B7EDC File Offset: 0x006B60DC
			public void method_0()
			{
				if (this.LoopEffect != null)
				{
					this.LoopEffect._secondaryAction = true;
					this.LoopEffect.Loop = false;
					this.LoopEffect.LoopEffect = default(TLoopedAmbiance);
				}
			}

			// Token: 0x060132FD RID: 78589 RVA: 0x002484EC File Offset: 0x002466EC
			public bool SecondaryAction()
			{
				return this._secondaryAction;
			}

			// Token: 0x060132FE RID: 78590 RVA: 0x002484F4 File Offset: 0x002466F4
			public LoopedAmbianceAffectedObject()
			{
			}

			// Token: 0x060132FF RID: 78591 RVA: 0x002484FC File Offset: 0x002466FC
			[CompilerGenerated]
			public void method_1()
			{
				this.LoopEffect.PerformTransition();
			}

			// Token: 0x0400FCE0 RID: 64736
			public bool Loop;

			// Token: 0x0400FCE1 RID: 64737
			public TLoopedAmbiance LoopEffect;

			// Token: 0x0400FCE2 RID: 64738
			public TUnityObject AffectedObject;

			// Token: 0x0400FCE3 RID: 64739
			[SerializeField]
			[HideInInspector]
			public bool _secondaryAction;
		}

		// Token: 0x02002D39 RID: 11577
		[Serializable]
		public class AffectedMultiShaders : MultiObjectAmbiance.AmbianceAffectedShader
		{
			// Token: 0x06013300 RID: 78592 RVA: 0x0024850E File Offset: 0x0024670E
			public override void InitLoopEffect()
			{
				base.InitLoopEffect();
				(this.LoopEffect as MultiObjectAmbiance.AffectedMultiShaders).ExtraShaders = this.ExtraShaders;
			}

			// Token: 0x06013301 RID: 78593 RVA: 0x006B7F30 File Offset: 0x006B6130
			public override void InitTween(Tween tween)
			{
				base.InitTween(tween);
				if (this.ExtraMaterials == null)
				{
					this.ExtraMaterials = this.ExtraShaders.Select(new Func<GameObject, Material>(this.method_3));
				}
				this.method_4();
				if (tween != null)
				{
					tween.onUpdate = new TweenCallback(this.method_4);
				}
			}

			// Token: 0x06013303 RID: 78595 RVA: 0x0024853F File Offset: 0x0024673F
			[CompilerGenerated]
			public Material method_3(GameObject x)
			{
				return x.GetComponent<Renderer>().materials[this.MaterialNumber];
			}

			// Token: 0x06013304 RID: 78596 RVA: 0x006B7F84 File Offset: 0x006B6184
			[CompilerGenerated]
			public void method_4()
			{
				foreach (Material material in this.ExtraMaterials)
				{
					if (!this.Float && !this.Random)
					{
						if (this.Color)
						{
							Color color = this.Material.GetColor(this.PropertyName);
							material.SetColor(this.PropertyName, color);
						}
					}
					else
					{
						float @float = this.Material.GetFloat(this.PropertyName);
						material.SetFloat(this.PropertyName, @float);
					}
				}
			}

			// Token: 0x0400FCE4 RID: 64740
			public List<GameObject> ExtraShaders = new List<GameObject>();

			// Token: 0x0400FCE5 RID: 64741
			[NonSerialized]
			public IEnumerable<Material> ExtraMaterials;
		}

		// Token: 0x02002D3A RID: 11578
		[Serializable]
		public class AmbianceAffectedShader : MultiObjectAmbiance.LoopedAmbianceAffectedObject<GameObject, MultiObjectAmbiance.AmbianceAffectedShader>
		{
			// Token: 0x06013305 RID: 78597 RVA: 0x006B8024 File Offset: 0x006B6224
			public override void PerformTransition()
			{
				float time = base.Parent.GetTime(base.MainObject);
				Tween tween = null;
				if (this.Material == null)
				{
					this.Material = this.AffectedObject.GetComponent<Renderer>().materials[this.MaterialNumber];
				}
				if (!(this.Material == null) && this.Material.HasProperty(this.PropertyName))
				{
					if (this.Float)
					{
						tween = this.Material.DOFloat(this.PropertyValue, this.PropertyName, time);
					}
					else if (this.Color)
					{
						tween = this.Material.DOColor(this.PropertyColor, this.PropertyName, time);
					}
					else if (this.Random)
					{
						tween = this.Material.DOFloat(this.PropertyRandom.Result, this.PropertyName, time);
					}
					if (tween != null)
					{
						tween.SetEase(base.Parent.TransitionType);
					}
					base.LoopTween(tween, this.AffectedObject, this.PropertyName + this.Material.name, Array.Empty<Tween>());
					return;
				}
				throw new NullReferenceException();
			}

			// Token: 0x06013306 RID: 78598 RVA: 0x00248553 File Offset: 0x00246753
			public override void InitLoopEffect()
			{
				base.InitLoopEffect();
				this.LoopEffect.PropertyName = this.PropertyName;
				this.LoopEffect.MaterialNumber = this.MaterialNumber;
			}

			// Token: 0x06013307 RID: 78599 RVA: 0x0024857D File Offset: 0x0024677D
			public void SetColor()
			{
				this.method_2();
				this.Color = true;
			}

			// Token: 0x06013308 RID: 78600 RVA: 0x0024858C File Offset: 0x0024678C
			public void SetFloat()
			{
				this.method_2();
				this.Float = true;
			}

			// Token: 0x06013309 RID: 78601 RVA: 0x0024859B File Offset: 0x0024679B
			public void SetRandom()
			{
				this.method_2();
				this.Random = true;
			}

			// Token: 0x0601330A RID: 78602 RVA: 0x002485AA File Offset: 0x002467AA
			public void method_2()
			{
				this.Float = false;
				this.Color = false;
				this.Random = false;
			}

			// Token: 0x0400FCE6 RID: 64742
			public string PropertyName;

			// Token: 0x0400FCE7 RID: 64743
			public int MaterialNumber;

			// Token: 0x0400FCE8 RID: 64744
			public bool Float = true;

			// Token: 0x0400FCE9 RID: 64745
			public bool Color;

			// Token: 0x0400FCEA RID: 64746
			public bool Random;

			// Token: 0x0400FCEB RID: 64747
			public float PropertyValue;

			// Token: 0x0400FCEC RID: 64748
			public Color PropertyColor;

			// Token: 0x0400FCED RID: 64749
			public RandomBetweenFloats PropertyRandom;

			// Token: 0x0400FCEE RID: 64750
			[NonSerialized]
			public Material Material;
		}

		// Token: 0x02002D3B RID: 11579
		[Serializable]
		public class AmbianceAffectedLight : MultiObjectAmbiance.LoopedAmbianceAffectedObject<Light, MultiObjectAmbiance.AmbianceAffectedLight>
		{
			// Token: 0x0601330C RID: 78604 RVA: 0x006B8148 File Offset: 0x006B6348
			public override void PerformTransition()
			{
				Tween tween = null;
				float time = base.Parent.GetTime(base.MainObject);
				TweenerCore<float, float, FloatOptions> tweenerCore = this.AffectedObject.DOIntensity(this.Intensity, time);
				tweenerCore.SetEase(base.Parent.TransitionType);
				if (this.ChangeColor)
				{
					tween = this.AffectedObject.DOColor(this.Color, time);
					tween.SetEase(base.Parent.TransitionType);
				}
				base.LoopTween(tweenerCore, this.AffectedObject, null, new Tween[]
				{
					tween
				});
			}

			// Token: 0x0400FCEF RID: 64751
			public float Intensity;

			// Token: 0x0400FCF0 RID: 64752
			public bool ChangeColor;

			// Token: 0x0400FCF1 RID: 64753
			public Color Color;
		}

		// Token: 0x02002D3C RID: 11580
		[Serializable]
		public class AmbianceAffectedFlicker : GClass2415
		{
			// Token: 0x0601330E RID: 78606 RVA: 0x002485D8 File Offset: 0x002467D8
			public override void PerformTransition()
			{
				this.AffectedFlicker.enabled = this.IsActive;
			}

			// Token: 0x0601330F RID: 78607 RVA: 0x002485EB File Offset: 0x002467EB
			public override void Disable()
			{
			}

			// Token: 0x06013310 RID: 78608 RVA: 0x002485ED File Offset: 0x002467ED
			public override void Destroy()
			{
			}

			// Token: 0x0400FCF2 RID: 64754
			public LightFlicker AffectedFlicker;

			// Token: 0x0400FCF3 RID: 64755
			public bool IsActive;
		}

		// Token: 0x02002D3D RID: 11581
		[Serializable]
		public class AmbianceAffectedGameObject : GClass2415
		{
			// Token: 0x06013312 RID: 78610 RVA: 0x002485F7 File Offset: 0x002467F7
			public override void PerformTransition()
			{
				this.AffectedObject.SetActive(this.IsActive);
			}

			// Token: 0x06013313 RID: 78611 RVA: 0x0024860A File Offset: 0x0024680A
			public override void Disable()
			{
			}

			// Token: 0x06013314 RID: 78612 RVA: 0x0024860C File Offset: 0x0024680C
			public override void Destroy()
			{
			}

			// Token: 0x0400FCF4 RID: 64756
			public GameObject AffectedObject;

			// Token: 0x0400FCF5 RID: 64757
			public bool IsActive;
		}

		// Token: 0x02002D3E RID: 11582
		[Serializable]
		public class AmbianceAffectedLamp : GClass2415
		{
			// Token: 0x06013316 RID: 78614 RVA: 0x006B81D4 File Offset: 0x006B63D4
			public override void PerformTransition()
			{
				if (this.Active)
				{
					this.AffectedObject.Switch(Turnable.EState.On);
					return;
				}
				if ((float)UnityEngine.Random.Range(0, 100) < this.FlickeringChance)
				{
					this.AffectedObject.Switch(Turnable.EState.ConstantFlickering);
					this.AffectedObject.FlickeringFreq = this.Flickering.Result;
					return;
				}
				this.AffectedObject.Switch(Turnable.EState.Off);
			}

			// Token: 0x06013317 RID: 78615 RVA: 0x00248616 File Offset: 0x00246816
			public override void Disable()
			{
			}

			// Token: 0x06013318 RID: 78616 RVA: 0x00248618 File Offset: 0x00246818
			public override void Destroy()
			{
			}

			// Token: 0x0400FCF6 RID: 64758
			public LampController AffectedObject;

			// Token: 0x0400FCF7 RID: 64759
			public bool Active = true;

			// Token: 0x0400FCF8 RID: 64760
			public RandomBetweenFloats Flickering;

			// Token: 0x0400FCF9 RID: 64761
			[Range(0f, 100f)]
			public float FlickeringChance;
		}

		// Token: 0x02002D3F RID: 11583
		[Serializable]
		public class AmbianceAffectedComponent : GClass2415
		{
			// Token: 0x0601331A RID: 78618 RVA: 0x00248629 File Offset: 0x00246829
			public override void PerformTransition()
			{
				this.AffectedComponent.Invoke(this.MethodName, 0f);
			}

			// Token: 0x0601331B RID: 78619 RVA: 0x00248641 File Offset: 0x00246841
			public override void Disable()
			{
			}

			// Token: 0x0601331C RID: 78620 RVA: 0x00248643 File Offset: 0x00246843
			public override void Destroy()
			{
			}

			// Token: 0x0400FCFA RID: 64762
			public MonoBehaviour AffectedComponent;

			// Token: 0x0400FCFB RID: 64763
			public string MethodName;
		}
	}
}
