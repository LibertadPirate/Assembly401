using System;
using System.Linq;
using System.Runtime.CompilerServices;
using MultiFlare;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001D1B RID: 7451
	public class GasLamp : Turnable
	{
		// Token: 0x0600E438 RID: 58424 RVA: 0x0020FBCA File Offset: 0x0020DDCA
		public void OnValidate()
		{
			base.CheckUniqueIdOnDuplicateEvent();
		}

		// Token: 0x0600E439 RID: 58425 RVA: 0x005A3CD0 File Offset: 0x005A1ED0
		public void Awake()
		{
			this.struct973_0 = base.GetComponentsInChildren<Light>().Select(new Func<Light, GasLamp.Struct973>(GasLamp.Class2718.class2718_0.method_0)).ToArray<GasLamp.Struct973>();
			this.struct974_0 = base.GetComponentsInChildren<FlareLight>().Select(new Func<FlareLight, GasLamp.Struct974>(GasLamp.Class2718.class2718_0.method_1)).ToArray<GasLamp.Struct974>();
			this._intensity = 1f;
			this.float_0 = 1f;
		}

		// Token: 0x0600E43A RID: 58426 RVA: 0x005A3D60 File Offset: 0x005A1F60
		public void Update()
		{
			if (Math.Abs(this._intensity - this.float_0) > 0.01f)
			{
				foreach (GasLamp.Struct973 @struct in this.struct973_0)
				{
					@struct.Light.intensity = @struct.OriginalIntensity * this._intensity;
				}
				GasLamp.Struct974[] array2 = this.struct974_0;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].Light.SetAlpha(0.7f * this._intensity);
				}
				this.float_0 = this._intensity;
			}
		}

		// Token: 0x0600E43B RID: 58427 RVA: 0x0020FBD2 File Offset: 0x0020DDD2
		public void PlaySound(AudioClip clip)
		{
			if (this._audioSource == null)
			{
				return;
			}
			this._audioSource.clip = clip;
			this._audioSource.Play();
		}

		// Token: 0x0600E43C RID: 58428 RVA: 0x0020FBFA File Offset: 0x0020DDFA
		public override void Switch(Turnable.EState switchTo)
		{
			base.GetComponent<Animator>().SetBool(GasLamp.int_0, switchTo == Turnable.EState.On);
		}

		// Token: 0x0400AC5B RID: 44123
		private static readonly int int_0 = Animator.StringToHash("On");

		// Token: 0x0400AC5C RID: 44124
		[SerializeField]
		private AudioSource _audioSource;

		// Token: 0x0400AC5D RID: 44125
		[SerializeField]
		private float _intensity;

		// Token: 0x0400AC5E RID: 44126
		private float float_0;

		// Token: 0x0400AC5F RID: 44127
		private GasLamp.Struct973[] struct973_0;

		// Token: 0x0400AC60 RID: 44128
		private GasLamp.Struct974[] struct974_0;

		// Token: 0x0200338B RID: 13195
		public enum FlickerSounds
		{
			// Token: 0x04011332 RID: 70450
			Flicker1,
			// Token: 0x04011333 RID: 70451
			Flicker2,
			// Token: 0x04011334 RID: 70452
			Flicker3,
			// Token: 0x04011335 RID: 70453
			Flicker4
		}

		// Token: 0x0200338C RID: 13196
		public struct Struct973
		{
			// Token: 0x04011336 RID: 70454
			public Light Light;

			// Token: 0x04011337 RID: 70455
			public float OriginalIntensity;
		}

		// Token: 0x0200338D RID: 13197
		public struct Struct974
		{
			// Token: 0x04011338 RID: 70456
			public FlareLight Light;

			// Token: 0x04011339 RID: 70457
			public float OriginalAlpha;
		}

		// Token: 0x0200338E RID: 13198
		[CompilerGenerated]
		[Serializable]
		public class Class2718
		{
			// Token: 0x060148A6 RID: 84134 RVA: 0x006F158C File Offset: 0x006EF78C
			public GasLamp.Struct973 method_0(Light x)
			{
				return new GasLamp.Struct973
				{
					Light = x,
					OriginalIntensity = x.intensity
				};
			}

			// Token: 0x060148A7 RID: 84135 RVA: 0x006F15B8 File Offset: 0x006EF7B8
			public GasLamp.Struct974 method_1(FlareLight x)
			{
				return new GasLamp.Struct974
				{
					Light = x,
					OriginalAlpha = x.Alpha
				};
			}

			// Token: 0x0401133A RID: 70458
			public static readonly GasLamp.Class2718 class2718_0 = new GasLamp.Class2718();

			// Token: 0x0401133B RID: 70459
			public static Func<Light, GasLamp.Struct973> func_0;

			// Token: 0x0401133C RID: 70460
			public static Func<FlareLight, GasLamp.Struct974> func_1;
		}
	}
}
