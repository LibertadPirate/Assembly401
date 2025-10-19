using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001F81 RID: 8065
	[UsedImplicitly]
	public class SubtitlesView : UIElement
	{
		// Token: 0x0600F89B RID: 63643 RVA: 0x005F0FC0 File Offset: 0x005EF1C0
		public void Show(ESubtitlesSource source)
		{
			base.HideGameObject();
			this.UI.Dispose();
			this.esubtitlesSource_0 = source;
			this.UI.AddDisposable<CompositeDisposableClass>(this.compositeDisposableClass);
			this.UI.AddDisposable(GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3564>(new Action<GClass3564>(this.method_0)));
			this.UI.AddDisposable(GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3551>(new Action<GClass3551>(this.method_1)));
		}

		// Token: 0x0600F89C RID: 63644 RVA: 0x0021FC58 File Offset: 0x0021DE58
		public void method_0(GClass3564 subtitlesEvent)
		{
			this.compositeDisposableClass.Dispose();
			if (subtitlesEvent.SubtitlesSource != this.esubtitlesSource_0)
			{
				return;
			}
			this.method_2(subtitlesEvent.CcData).HandleExceptions();
		}

		// Token: 0x0600F89D RID: 63645 RVA: 0x0021FC85 File Offset: 0x0021DE85
		public void method_1(GClass3551 endEvent)
		{
			if (endEvent.SubtitlesSource != this.esubtitlesSource_0)
			{
				return;
			}
			this.compositeDisposableClass.Dispose();
			this.hashSet_0.Clear();
			this._textField.text = string.Empty;
			base.HideGameObject();
		}

		// Token: 0x0600F89E RID: 63646 RVA: 0x005F103C File Offset: 0x005EF23C
		public Task method_2(IEnumerable<GClass4073> ccData)
		{
			SubtitlesView.Struct1176 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.subtitlesView_0 = this;
			@struct.ccData = ccData;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<SubtitlesView.Struct1176>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F89F RID: 63647 RVA: 0x0021FCC2 File Offset: 0x0021DEC2
		public void method_3(GClass2314.GClass2315 line)
		{
			this.method_4(line).HandleExceptions();
		}

		// Token: 0x0600F8A0 RID: 63648 RVA: 0x005F1088 File Offset: 0x005EF288
		public Task method_4(GClass2314.GClass2315 line)
		{
			SubtitlesView.Struct1175 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.subtitlesView_0 = this;
			@struct.line = line;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<SubtitlesView.Struct1175>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F8A1 RID: 63649 RVA: 0x005F10D4 File Offset: 0x005EF2D4
		public void method_5()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (GClass2314.GClass2315 gclass in this.hashSet_0)
			{
				stringBuilder.AppendLine(gclass.Text);
			}
			string text = stringBuilder.ToString();
			this._textField.text = text;
			if (string.IsNullOrEmpty(text))
			{
				base.HideGameObject();
				return;
			}
			base.ShowGameObject();
		}

		// Token: 0x0400BE7B RID: 48763
		[SerializeField]
		private TMP_Text _textField;

		// Token: 0x0400BE7C RID: 48764
		private ESubtitlesSource esubtitlesSource_0;

		// Token: 0x0400BE7D RID: 48765
		private readonly CompositeDisposableClass compositeDisposableClass = new CompositeDisposableClass();

		// Token: 0x0400BE7E RID: 48766
		private readonly HashSet<GClass2314.GClass2315> hashSet_0 = new HashSet<GClass2314.GClass2315>();
	}
}
