using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.RocketLauncher.Explosion
{
	// Token: 0x02002101 RID: 8449
	public class ExplosionTester : MonoBehaviour
	{
		// Token: 0x0601083C RID: 67644 RVA: 0x0022BE39 File Offset: 0x0022A039
		public void Update()
		{
			if (Input.GetKeyDown(this._explodeKey) && !this.bool_0)
			{
				this.method_0();
				base.StartCoroutine(this.method_1());
				return;
			}
		}

		// Token: 0x0601083D RID: 67645 RVA: 0x0062FBF4 File Offset: 0x0062DDF4
		public void method_0()
		{
			if (this.gclass3982_0 != null)
			{
				return;
			}
			ExplosionTester.Class3535 settings = new ExplosionTester.Class3535(this._duration, this._particleSize, this._capacity);
			this.gclass3982_0 = new GClass3982();
			this.gclass3982_0.Initialize(this._material, settings, this._thermalVision);
		}

		// Token: 0x0601083E RID: 67646 RVA: 0x0022BE64 File Offset: 0x0022A064
		public IEnumerator method_1()
		{
			ExplosionTester.Class3536 @class = new ExplosionTester.Class3536(0);
			@class.explosionTester_0 = this;
			return @class;
		}

		// Token: 0x0601083F RID: 67647 RVA: 0x0062FC48 File Offset: 0x0062DE48
		public IEnumerable<GStruct455> method_2()
		{
			List<GStruct455> list = new List<GStruct455>();
			for (int i = 0; i < 1000; i++)
			{
				list.Add(new GStruct455
				{
					WorldPosition = base.transform.position + UnityEngine.Random.onUnitSphere * this._radius
				});
			}
			return list;
		}

		// Token: 0x06010840 RID: 67648 RVA: 0x0062FCA4 File Offset: 0x0062DEA4
		public IEnumerable<GStruct455> method_3()
		{
			List<GStruct455> list = new List<GStruct455>();
			for (int i = 0; i < 200; i++)
			{
				list.Add(new GStruct455
				{
					WorldPosition = base.transform.position + UnityEngine.Random.onUnitSphere * UnityEngine.Random.Range(this._radius / 2f, this._radius)
				});
			}
			return list;
		}

		// Token: 0x0400CB66 RID: 52070
		private GClass3982 gclass3982_0;

		// Token: 0x0400CB67 RID: 52071
		private bool bool_0;

		// Token: 0x0400CB68 RID: 52072
		[SerializeField]
		private Material _material;

		// Token: 0x0400CB69 RID: 52073
		[SerializeField]
		private float _radius;

		// Token: 0x0400CB6A RID: 52074
		[SerializeField]
		private float _particleSize;

		// Token: 0x0400CB6B RID: 52075
		[SerializeField]
		private float _duration;

		// Token: 0x0400CB6C RID: 52076
		[SerializeField]
		private int _capacity;

		// Token: 0x0400CB6D RID: 52077
		[SerializeField]
		private KeyCode _explodeKey;

		// Token: 0x0400CB6E RID: 52078
		[SerializeField]
		private Gradient _thermalVision;

		// Token: 0x02003878 RID: 14456
		public class Class3535 : GInterface512
		{
			// Token: 0x17003515 RID: 13589
			// (get) Token: 0x0601580D RID: 88077 RVA: 0x00261FBD File Offset: 0x002601BD
			public float Duration { get; }

			// Token: 0x17003516 RID: 13590
			// (get) Token: 0x0601580E RID: 88078 RVA: 0x00261FC5 File Offset: 0x002601C5
			public float ParticleSize { get; }

			// Token: 0x17003517 RID: 13591
			// (get) Token: 0x0601580F RID: 88079 RVA: 0x00261FCD File Offset: 0x002601CD
			public int Capacity { get; }

			// Token: 0x06015810 RID: 88080 RVA: 0x00261FD5 File Offset: 0x002601D5
			public Class3535(float duration, float particleSize, int capacity)
			{
				this.Duration = duration;
				this.ParticleSize = particleSize;
				this.Capacity = capacity;
			}

			// Token: 0x04012446 RID: 74822
			[CompilerGenerated]
			[NonSerialized]
			public float Float_0;

			// Token: 0x04012447 RID: 74823
			[CompilerGenerated]
			[NonSerialized]
			public float Float_1;

			// Token: 0x04012448 RID: 74824
			[CompilerGenerated]
			[NonSerialized]
			public int Int_0;
		}
	}
}
