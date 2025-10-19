using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.SpeedTree;
using UnityEngine;

namespace EFT.Weather
{
	// Token: 0x0200157A RID: 5498
	public class WindController : MonoBehaviour
	{
		// Token: 0x0600AE58 RID: 44632 RVA: 0x001EBF34 File Offset: 0x001EA134
		public void OnValidate()
		{
			Shader.SetGlobalFloat(WindController.int_0, this.BilboardTreesWindMultiplier);
		}

		// Token: 0x0600AE59 RID: 44633 RVA: 0x001EBF46 File Offset: 0x001EA146
		public void Awake()
		{
			this.SetWind(this.defaultWindVector);
			Shader.SetGlobalFloat(WindController.int_0, this.BilboardTreesWindMultiplier);
		}

		// Token: 0x0600AE5A RID: 44634 RVA: 0x0050CD44 File Offset: 0x0050AF44
		public void SetWind(TreeWind.Settings[] windSettings)
		{
			Class2117 @class = this.class2117_0;
			if (@class != null)
			{
				@class.Dispose();
			}
			this.class2117_0 = null;
			if (this._windShader == null)
			{
				Debug.LogError("Invalid wind calculation shader");
				return;
			}
			if (windSettings != null && windSettings.Length != 0)
			{
				GStruct309[] windParams = windSettings.Select(new Func<TreeWind.Settings, GStruct309>(WindController.Class2118.class2118_0.method_0)).ToArray<GStruct309>();
				this.class2117_0 = Class2117.smethod_0(this._windShader, windParams, 0.3f);
				return;
			}
			Debug.LogError("Invalid windSettings");
		}

		// Token: 0x0600AE5B RID: 44635 RVA: 0x001EBF64 File Offset: 0x001EA164
		public void SetWind(Vector2 wind)
		{
			this.method_0(wind);
			this.Wires.Update(wind);
		}

		// Token: 0x0600AE5C RID: 44636 RVA: 0x0050CDD8 File Offset: 0x0050AFD8
		public void method_0(Vector2 wind)
		{
			float num = wind.magnitude;
			Vector2 vector = wind.normalized;
			if (num < 0.0001f)
			{
				vector = Vector2.one;
			}
			num = Mathf.Clamp(num, 0.0001f, 0.99999f);
			wind = vector * num;
			Shader.SetGlobalVector(WindController.int_1, wind);
			Shader.SetGlobalVector(WindController.int_2, this.vector2_0);
			Shader.SetGlobalVector(WindController.int_3, new Vector4(vector.x, 0f, vector.y, num));
			this.vector2_0 = wind;
			Class2117 @class = this.class2117_0;
			if (@class == null)
			{
				return;
			}
			@class.method_4(wind);
		}

		// Token: 0x0600AE5D RID: 44637 RVA: 0x001EBF79 File Offset: 0x001EA179
		public void OnDestroy()
		{
			Class2117 @class = this.class2117_0;
			if (@class != null)
			{
				@class.Dispose();
			}
			this.class2117_0 = null;
			this.method_0(this.defaultWindVector);
		}

		// Token: 0x04008D39 RID: 36153
		private static readonly int int_0 = Shader.PropertyToID("_BilboardTreesWindPower");

		// Token: 0x04008D3A RID: 36154
		private static readonly int int_1 = Shader.PropertyToID("_WindVector");

		// Token: 0x04008D3B RID: 36155
		private static readonly int int_2 = Shader.PropertyToID("_PrevWindVector");

		// Token: 0x04008D3C RID: 36156
		private static readonly int int_3 = Shader.PropertyToID("_ST_WindVector");

		// Token: 0x04008D3D RID: 36157
		public ComputeShader _windShader;

		// Token: 0x04008D3E RID: 36158
		public WiresController Wires;

		// Token: 0x04008D3F RID: 36159
		public float RainWindMultiplier = 1f;

		// Token: 0x04008D40 RID: 36160
		public float CloudWindMultiplier = 1f;

		// Token: 0x04008D41 RID: 36161
		public float BilboardTreesWindMultiplier = 0.4f;

		// Token: 0x04008D42 RID: 36162
		[SerializeField]
		private Vector2 defaultWindVector = new Vector2(0.05f, 0.1f);

		// Token: 0x04008D43 RID: 36163
		private Vector2 vector2_0 = Vector2.zero;

		// Token: 0x04008D44 RID: 36164
		private Class2117 class2117_0;

		// Token: 0x02002EF7 RID: 12023
		[CompilerGenerated]
		[Serializable]
		public class Class2118
		{
			// Token: 0x060137CE RID: 79822 RVA: 0x0024BA09 File Offset: 0x00249C09
			public GStruct309 method_0(TreeWind.Settings settings)
			{
				return Class2116.smethod_0(settings);
			}

			// Token: 0x040103CB RID: 66507
			public static readonly WindController.Class2118 class2118_0 = new WindController.Class2118();

			// Token: 0x040103CC RID: 66508
			public static Func<TreeWind.Settings, GStruct309> func_0;
		}
	}
}
