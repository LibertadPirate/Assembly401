using System;
using UnityEngine;

namespace EFT.Visual
{
	// Token: 0x0200135A RID: 4954
	[ExecuteInEditMode]
	public class Flicker : MonoBehaviour, GInterface31
	{
		// Token: 0x06009E9E RID: 40606 RVA: 0x001E1670 File Offset: 0x001DF870
		public virtual void Awake()
		{
			if (this.RandomTimeShift)
			{
				this.TimeShift = UnityEngine.Random.value * 300f;
			}
			this.RandomSeed = UnityEngine.Random.value * 10f;
		}

		// Token: 0x06009E9F RID: 40607 RVA: 0x001E169C File Offset: 0x001DF89C
		public virtual void OnEnable()
		{
			GClass862.RegisterInSystem<Flicker>(this);
		}

		// Token: 0x06009EA0 RID: 40608 RVA: 0x001E16A4 File Offset: 0x001DF8A4
		public virtual void OnDisable()
		{
			GClass862.UnregisterInSystem<Flicker>(this);
		}

		// Token: 0x06009EA1 RID: 40609 RVA: 0x001E16AC File Offset: 0x001DF8AC
		public virtual void OnDestroy()
		{
		}

		// Token: 0x06009EA2 RID: 40610 RVA: 0x001E16AE File Offset: 0x001DF8AE
		public void SetCurve(AnimationCurve curve)
		{
			this.Curve = curve;
		}

		// Token: 0x06009EA3 RID: 40611 RVA: 0x001E16B7 File Offset: 0x001DF8B7
		public virtual void ManualUpdate()
		{
		}

		// Token: 0x040080D4 RID: 32980
		[SerializeField]
		protected float Frequency = 1f;

		// Token: 0x040080D5 RID: 32981
		[SerializeField]
		protected float Intensity = 1f;

		// Token: 0x040080D6 RID: 32982
		[SerializeField]
		protected float IntensityShift;

		// Token: 0x040080D7 RID: 32983
		[SerializeField]
		protected float TimeShift;

		// Token: 0x040080D8 RID: 32984
		[SerializeField]
		protected AnimationCurve Curve;

		// Token: 0x040080D9 RID: 32985
		[SerializeField]
		protected Flicker.ECurveType Generate;

		// Token: 0x040080DA RID: 32986
		[SerializeField]
		protected bool RandomTimeShift;

		// Token: 0x040080DB RID: 32987
		[SerializeField]
		protected bool FullRandomCurve;

		// Token: 0x040080DC RID: 32988
		public float CullingCoef = 1f;

		// Token: 0x040080DD RID: 32989
		protected float RandomSeed;

		// Token: 0x02002CFB RID: 11515
		public enum ECurveType
		{
			// Token: 0x0400FC56 RID: 64598
			SelectTypeForGenerate,
			// Token: 0x0400FC57 RID: 64599
			Random,
			// Token: 0x0400FC58 RID: 64600
			Sin,
			// Token: 0x0400FC59 RID: 64601
			Triangle,
			// Token: 0x0400FC5A RID: 64602
			Saw,
			// Token: 0x0400FC5B RID: 64603
			Square
		}
	}
}
