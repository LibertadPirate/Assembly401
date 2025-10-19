using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using DG.Tweening;
using EFT.Hideout;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001D18 RID: 7448
	public class GarlandSwitcher : InteractiveAmbianceObject<GarlandSwitcher.GarlandPattern>, GInterface467
	{
		// Token: 0x1700276B RID: 10091
		// (get) Token: 0x0600E416 RID: 58390 RVA: 0x0020FA0D File Offset: 0x0020DC0D
		// (set) Token: 0x0600E417 RID: 58391 RVA: 0x0020FA15 File Offset: 0x0020DC15
		public new bool Enabled
		{
			get
			{
				return base.Enabled;
			}
			set
			{
				base.SetEnable(value);
				this.Switch(this.estate_0);
			}
		}

		// Token: 0x0600E418 RID: 58392 RVA: 0x005A363C File Offset: 0x005A183C
		public override Task<bool> PerformInteraction(ELightStatus status)
		{
			GarlandSwitcher.Struct972 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.garlandSwitcher_0 = this;
			@struct.status = status;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<GarlandSwitcher.Struct972>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600E419 RID: 58393 RVA: 0x005A3688 File Offset: 0x005A1888
		public void Switch(Turnable.EState switchTo)
		{
			this.estate_0 = switchTo;
			if (!this.Enabled)
			{
				switchTo = Turnable.EState.Off;
			}
			if (this.dictionary_1 == null)
			{
				this.dictionary_1 = new Dictionary<GarlandSwitcher.ELightType, Material>();
				foreach (KeyValuePair<GarlandSwitcher.ELightType, int> keyValuePair in this._materialIndexes)
				{
					GarlandSwitcher.ELightType elightType;
					int num;
					keyValuePair.Deconstruct(out elightType, out num);
					GarlandSwitcher.ELightType key = elightType;
					int num2 = num;
					Material value = this._garland.GetComponent<Renderer>().materials[num2];
					this.dictionary_1.Add(key, value);
				}
			}
			if (!this.bool_4 && (switchTo == Turnable.EState.On || switchTo == Turnable.EState.TurningOn || switchTo == Turnable.EState.ConstantFlickering))
			{
				switchTo = Turnable.EState.Off;
			}
			switch (switchTo)
			{
			case Turnable.EState.TurningOn:
			case Turnable.EState.TurningOff:
			case Turnable.EState.Off:
			case Turnable.EState.Destroyed:
			case Turnable.EState.ConstantFlickering:
				this.TurnOff();
				return;
			case Turnable.EState.On:
				this.method_1(this.epatternType_0, this.float_0);
				return;
			default:
				throw new ArgumentOutOfRangeException("switchTo", switchTo, null);
			}
		}

		// Token: 0x0600E41A RID: 58394 RVA: 0x0020FA2A File Offset: 0x0020DC2A
		public void TurnOn()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600E41B RID: 58395 RVA: 0x0020FA31 File Offset: 0x0020DC31
		public void TurnOff()
		{
			this.class2713_0.Reset();
			this.method_3(GarlandSwitcher.ELightType.None);
		}

		// Token: 0x0600E41C RID: 58396 RVA: 0x0020FA45 File Offset: 0x0020DC45
		public void method_1(GarlandSwitcher.EPatternType pattern, float speed)
		{
			this.float_0 = speed;
			this.epatternType_0 = pattern;
			if (!this.Enabled)
			{
				return;
			}
			if (pattern == GarlandSwitcher.EPatternType.Linear)
			{
				this.method_2();
				return;
			}
		}

		// Token: 0x0600E41D RID: 58397 RVA: 0x0020FA68 File Offset: 0x0020DC68
		public void method_2()
		{
			GarlandSwitcher.Class2715 @class = new GarlandSwitcher.Class2715();
			@class.garlandSwitcher_0 = this;
			@class.index = 0;
			@class.method_0();
		}

		// Token: 0x0600E41E RID: 58398 RVA: 0x005A3790 File Offset: 0x005A1990
		public void method_3(GarlandSwitcher.ELightType color)
		{
			foreach (KeyValuePair<GarlandSwitcher.ELightType, List<Light>> keyValuePair in this._lights)
			{
				GarlandSwitcher.ELightType elightType;
				List<Light> list;
				keyValuePair.Deconstruct(out elightType, out list);
				GarlandSwitcher.ELightType elightType2 = elightType;
				List<Light> list2 = list;
				bool active = color == elightType2 || color == GarlandSwitcher.ELightType.Any;
				foreach (Light light in list2)
				{
					this.method_4(light, active);
				}
			}
			foreach (KeyValuePair<GarlandSwitcher.ELightType, Material> keyValuePair2 in this.dictionary_1)
			{
				GarlandSwitcher.ELightType elightType;
				Material material;
				keyValuePair2.Deconstruct(out elightType, out material);
				GarlandSwitcher.ELightType elightType3 = elightType;
				Material material2 = material;
				bool active2 = color == elightType3 || color == GarlandSwitcher.ELightType.Any;
				this.method_5(material2, active2);
			}
		}

		// Token: 0x0600E41F RID: 58399 RVA: 0x0020FA82 File Offset: 0x0020DC82
		public void method_4(Light light, bool active)
		{
			light.DOKill(false);
			light.DOIntensity(active ? this.Intensity : 0f, this.float_0);
		}

		// Token: 0x0600E420 RID: 58400 RVA: 0x0020FAA9 File Offset: 0x0020DCA9
		public void method_5(Material material, bool active)
		{
			material.DOKill(false);
			material.DOFloat(active ? this.EmissionPower : 0f, "_EmissionPower", this.float_0);
		}

		// Token: 0x0600E422 RID: 58402 RVA: 0x0020FAD5 File Offset: 0x0020DCD5
		[CompilerGenerated]
		[DebuggerHidden]
		public Task<bool> method_6(ELightStatus status)
		{
			return base.PerformInteraction(status);
		}

		// Token: 0x0400AC47 RID: 44103
		[SerializeField]
		private Dictionary<GarlandSwitcher.ELightType, List<Light>> _lights;

		// Token: 0x0400AC48 RID: 44104
		[SerializeField]
		private Dictionary<GarlandSwitcher.ELightType, int> _materialIndexes;

		// Token: 0x0400AC49 RID: 44105
		[SerializeField]
		private GameObject _garland;

		// Token: 0x0400AC4A RID: 44106
		[SerializeField]
		private List<GarlandSwitcher.ELightType> _order;

		// Token: 0x0400AC4B RID: 44107
		public float Intensity = 0.3f;

		// Token: 0x0400AC4C RID: 44108
		public float EmissionPower = 3.01f;

		// Token: 0x0400AC4D RID: 44109
		private Dictionary<GarlandSwitcher.ELightType, Material> dictionary_1;

		// Token: 0x0400AC4E RID: 44110
		private bool bool_4 = true;

		// Token: 0x0400AC4F RID: 44111
		private float float_0 = 0.5f;

		// Token: 0x0400AC50 RID: 44112
		private GarlandSwitcher.EPatternType epatternType_0;

		// Token: 0x0400AC51 RID: 44113
		private Turnable.EState estate_0 = Turnable.EState.Off;

		// Token: 0x0400AC52 RID: 44114
		private GarlandSwitcher.Class2713 class2713_0 = new GarlandSwitcher.Class2713();

		// Token: 0x02003383 RID: 13187
		public enum ELightType
		{
			// Token: 0x04011314 RID: 70420
			None,
			// Token: 0x04011315 RID: 70421
			Green,
			// Token: 0x04011316 RID: 70422
			Blue,
			// Token: 0x04011317 RID: 70423
			Red,
			// Token: 0x04011318 RID: 70424
			Any = 100
		}

		// Token: 0x02003384 RID: 13188
		public enum EPatternType
		{
			// Token: 0x0401131A RID: 70426
			Linear,
			// Token: 0x0401131B RID: 70427
			Random,
			// Token: 0x0401131C RID: 70428
			OnOff
		}

		// Token: 0x02003385 RID: 13189
		public class Class2713
		{
			// Token: 0x0601488F RID: 84111 RVA: 0x006F1238 File Offset: 0x006EF438
			public void Run(float time, Action callback)
			{
				GarlandSwitcher.Class2713.Class2714 @class = new GarlandSwitcher.Class2713.Class2714();
				@class.callback = callback;
				this.Action_0 = new Action(@class.method_0);
				this.method_0(time).HandleExceptions();
			}

			// Token: 0x06014890 RID: 84112 RVA: 0x00256F5B File Offset: 0x0025515B
			public void Reset()
			{
				this.Action_0 = null;
			}

			// Token: 0x06014891 RID: 84113 RVA: 0x006F1270 File Offset: 0x006EF470
			public Task method_0(float time)
			{
				GarlandSwitcher.Class2713.Struct971 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
				@struct.class2713_0 = this;
				@struct.time = time;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<GarlandSwitcher.Class2713.Struct971>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x0401131D RID: 70429
			[NonSerialized]
			public Action Action_0;

			// Token: 0x02003AB5 RID: 15029
			[CompilerGenerated]
			public class Class2714
			{
				// Token: 0x060161A7 RID: 90535 RVA: 0x00269AE7 File Offset: 0x00267CE7
				public void method_0()
				{
					this.callback();
				}

				// Token: 0x04012C03 RID: 76803
				public Action callback;
			}
		}

		// Token: 0x02003386 RID: 13190
		[Serializable]
		public class GarlandPattern
		{
			// Token: 0x0401131E RID: 70430
			public bool Active;

			// Token: 0x0401131F RID: 70431
			public float Speed = 0.5f;
		}

		// Token: 0x02003387 RID: 13191
		[CompilerGenerated]
		public class Class2715
		{
			// Token: 0x06014895 RID: 84117 RVA: 0x006F12BC File Offset: 0x006EF4BC
			public void method_0()
			{
				if (this.garlandSwitcher_0 == null)
				{
					return;
				}
				if (this.index >= this.garlandSwitcher_0._order.Count)
				{
					this.index = 0;
				}
				this.garlandSwitcher_0.method_3(this.garlandSwitcher_0._order[this.index]);
				int num = this.index + 1;
				this.index = num;
				this.garlandSwitcher_0.class2713_0.Run(this.garlandSwitcher_0.float_0, new Action(this.method_0));
			}

			// Token: 0x04011320 RID: 70432
			public GarlandSwitcher garlandSwitcher_0;

			// Token: 0x04011321 RID: 70433
			public int index;
		}
	}
}
