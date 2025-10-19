using System;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D53 RID: 7507
	[UsedImplicitly]
	public class DialogTreeView : UIElement
	{
		// Token: 0x0600E5CF RID: 58831 RVA: 0x00210D41 File Offset: 0x0020EF41
		[UsedImplicitly]
		public void Awake()
		{
			this.Show(null);
		}

		// Token: 0x0600E5D0 RID: 58832 RVA: 0x005AA630 File Offset: 0x005A8830
		public void Show(GClass3665 dialog = null)
		{
			this.UI.Dispose();
			this.gclass3665_0 = dialog;
			this._dialogPlayer.Close();
			this.UI.SubscribeEvent(this._playButton.onClick, new UnityAction(this.method_3));
			this.UI.SubscribeEvent(this._saveButton.onClick, new UnityAction(this.method_0));
			this.UI.SubscribeEvent(this._loadButton.onClick, new UnityAction(this.method_1));
			this.UI.SubscribeEvent(this._importButton.onClick, new UnityAction(this.method_2));
			base.ShowGameObject();
		}

		// Token: 0x0600E5D1 RID: 58833 RVA: 0x00210D4A File Offset: 0x0020EF4A
		public void method_0()
		{
			GUIUtility.systemCopyBuffer = JsonConvert.SerializeObject(this.gclass3665_0, JsonSerializerSettingsClass.Converters);
		}

		// Token: 0x0600E5D2 RID: 58834 RVA: 0x005AA6E8 File Offset: 0x005A88E8
		public void method_1()
		{
			string systemCopyBuffer = GUIUtility.systemCopyBuffer;
			try
			{
				GClass3665 dialog = JsonConvert.DeserializeObject<GClass3665>(systemCopyBuffer, JsonSerializerSettingsClass.Converters);
				this.Show(dialog);
				this._dialogPlayer.Show(this.gclass3665_0);
			}
			catch (JsonSerializationException)
			{
				JsonParserClass.LogJsonDeserializationError<GClass3601>(systemCopyBuffer);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}

		// Token: 0x0600E5D3 RID: 58835 RVA: 0x005AA750 File Offset: 0x005A8950
		public void method_2()
		{
			string systemCopyBuffer = GUIUtility.systemCopyBuffer;
			try
			{
				GClass3601 gclass = JsonConvert.DeserializeObject<GClass3601>(systemCopyBuffer, JsonSerializerSettingsClass.Converters);
				this.Show(gclass.DialogTemplate);
				this._dialogPlayer.Show(this.gclass3665_0);
				string text = JsonConvert.SerializeObject(gclass.DialogTemplate, JsonSerializerSettingsClass.Converters);
				Debug.Log(text);
				GUIUtility.systemCopyBuffer = text;
			}
			catch (JsonSerializationException)
			{
				JsonParserClass.LogJsonDeserializationError<GClass3601>(systemCopyBuffer);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}

		// Token: 0x0600E5D6 RID: 58838 RVA: 0x00210DA1 File Offset: 0x0020EFA1
		[CompilerGenerated]
		public void method_3()
		{
			this._dialogPlayer.Show(this.gclass3665_0);
		}

		// Token: 0x0400ADF0 RID: 44528
		public static readonly Color32 UserColor = new Color32(153, 157, 85, byte.MaxValue);

		// Token: 0x0400ADF1 RID: 44529
		public static readonly Color32 TraderColor = new Color32(107, 156, 154, byte.MaxValue);

		// Token: 0x0400ADF2 RID: 44530
		[SerializeField]
		[UsedImplicitly]
		private Button _playButton;

		// Token: 0x0400ADF3 RID: 44531
		[SerializeField]
		[UsedImplicitly]
		private DialogPlayerView _dialogPlayer;

		// Token: 0x0400ADF4 RID: 44532
		[SerializeField]
		[UsedImplicitly]
		private Button _saveButton;

		// Token: 0x0400ADF5 RID: 44533
		[SerializeField]
		[UsedImplicitly]
		private Button _loadButton;

		// Token: 0x0400ADF6 RID: 44534
		[SerializeField]
		[UsedImplicitly]
		private Button _importButton;

		// Token: 0x0400ADF7 RID: 44535
		private GClass3665 gclass3665_0;
	}
}
