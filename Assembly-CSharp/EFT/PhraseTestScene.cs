using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;

namespace EFT
{
	// Token: 0x020012F7 RID: 4855
	public class PhraseTestScene : MonoBehaviour
	{
		// Token: 0x06009C48 RID: 40008 RVA: 0x001DFA9D File Offset: 0x001DDC9D
		public void Awake()
		{
			this.method_0();
		}

		// Token: 0x06009C49 RID: 40009 RVA: 0x004D4E30 File Offset: 0x004D3030
		public void method_0()
		{
			PhraseTestScene.Struct575 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.phraseTestScene_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<PhraseTestScene.Struct575>(ref @struct);
		}

		// Token: 0x06009C4A RID: 40010 RVA: 0x004D4E68 File Offset: 0x004D3068
		public Task method_1()
		{
			PhraseTestScene.Struct574 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<PhraseTestScene.Struct574>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x04007ECA RID: 32458
		private const string string_0 = "assets/content/audio/prefabs/phrases/bear/bearsashaphrasesounds.bundle";

		// Token: 0x04007ECB RID: 32459
		[SerializeField]
		private Camera _camera;
	}
}
