using System;
using System.Collections.Generic;
using UnityEngine;

namespace AmplifyImpostors
{
	// Token: 0x020021D8 RID: 8664
	[CreateAssetMenu(fileName = "New Bake Preset", order = 86)]
	public class AmplifyImpostorBakePreset : ScriptableObject
	{
		// Token: 0x0400CE7C RID: 52860
		[SerializeField]
		public Shader BakeShader;

		// Token: 0x0400CE7D RID: 52861
		[SerializeField]
		public Shader RuntimeShader;

		// Token: 0x0400CE7E RID: 52862
		[SerializeField]
		public PresetPipeline Pipeline;

		// Token: 0x0400CE7F RID: 52863
		[SerializeField]
		public int AlphaIndex;

		// Token: 0x0400CE80 RID: 52864
		[SerializeField]
		public List<TextureOutput> Output = new List<TextureOutput>();
	}
}
