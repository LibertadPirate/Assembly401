using System;
using System.Globalization;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C59 RID: 3161
	[Serializable]
	public class ShaderInstance
	{
		// Token: 0x060061B8 RID: 25016 RVA: 0x00408684 File Offset: 0x00406884
		public ShaderInstance(string name, Shader instancedShader, bool isOriginalInstanced, string extensionCode = null)
		{
			this.name = name;
			this.instancedShader = instancedShader;
			this.modifiedDate = EFTDateTimeClass.Now.ToString("MM/dd/yyyy HH:mm:ss.fff", CultureInfo.InvariantCulture);
			this.isOriginalInstanced = isOriginalInstanced;
			this.extensionCode = extensionCode;
		}

		// Token: 0x060061B9 RID: 25017 RVA: 0x004086D4 File Offset: 0x004068D4
		public virtual void Regenerate()
		{
			if (this.isOriginalInstanced)
			{
				this.instancedShader = GClass1274.CreateInstancedShader(this.instancedShader, true);
				return;
			}
			Shader shader = Shader.Find(this.name);
			if (shader != null)
			{
				this.instancedShader = GClass1274.CreateInstancedShader(shader, false);
				this.modifiedDate = EFTDateTimeClass.Now.ToString("MM/dd/yyyy HH:mm:ss.fff", CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x04005742 RID: 22338
		public string name;

		// Token: 0x04005743 RID: 22339
		public Shader instancedShader;

		// Token: 0x04005744 RID: 22340
		public string modifiedDate;

		// Token: 0x04005745 RID: 22341
		public bool isOriginalInstanced;

		// Token: 0x04005746 RID: 22342
		public string extensionCode;
	}
}
