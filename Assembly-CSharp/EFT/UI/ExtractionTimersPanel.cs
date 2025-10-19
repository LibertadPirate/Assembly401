using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Comfort.Common;
using EFT.Interactive;
using EFT.Interactive.SecretExfiltrations;
using EFT.UI.BattleTimer;
using EFT.Vehicle;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DBC RID: 7612
	public class ExtractionTimersPanel : UIElement
	{
		// Token: 0x17002809 RID: 10249
		// (get) Token: 0x0600E928 RID: 59688 RVA: 0x00213A74 File Offset: 0x00211C74
		// (set) Token: 0x0600E929 RID: 59689 RVA: 0x00213A7C File Offset: 0x00211C7C
		public string ProfileId { get; set; }

		// Token: 0x0600E92A RID: 59690 RVA: 0x005B567C File Offset: 0x005B387C
		public void Awake()
		{
			this._timerPanelTemplate.gameObject.SetActive(false);
			this.stringBuilder_0 = new StringBuilder("00:00:00".Length, "00:00:00".Length);
			this.canvasGroup_0 = base.gameObject.GetOrAddComponent<CanvasGroup>();
		}

		// Token: 0x0600E92B RID: 59691 RVA: 0x005B56CC File Offset: 0x005B38CC
		public void Update()
		{
			if (this.bool_2)
			{
				int playerBufferZoneUsageTimeLeft = BufferZoneControllerClass.Instance.GetPlayerBufferZoneUsageTimeLeft(this.ProfileId);
				this.bool_1 = (playerBufferZoneUsageTimeLeft <= 60);
				if (this.bool_1 && this.exitTimerPanel_0 != null && this.exitTimerPanel_0.transform.parent != this._mainContainer && this.bool_0)
				{
					this.exitTimerPanel_0.transform.SetParent(this._mainContainer);
					this.exitTimerPanel_0.RectTransform().sizeDelta = new Vector2(this._timersPanel.rect.width, this.exitTimerPanel_0.RectTransform().rect.height);
					this.exitTimerPanel_0.transform.SetSiblingIndex(0);
				}
				if (!this.bool_0)
				{
					this.exitTimerPanel_0.HideGameObject();
				}
				if (this.bool_1 && this.bool_0)
				{
					this.exitTimerPanel_0.ShowGameObject();
				}
			}
		}

		// Token: 0x0600E92C RID: 59692 RVA: 0x005B57DC File Offset: 0x005B39DC
		public void SetTime(DateTime dateTime, EPlayerSide side, float seconds, ExfiltrationPoint[] points, SecretExfiltrationPoint[] secretPoints)
		{
			ExtractionTimersPanel.Class2793 @class = new ExtractionTimersPanel.Class2793();
			@class.extractionTimersPanel_0 = this;
			this.dateTime_0 = dateTime;
			this.eplayerSide_0 = side;
			base.ShowGameObject();
			this._mainTimerPanel.Show(this.dateTime_0.AddSeconds((double)seconds), this.stringBuilder_0, EMainTimerState.FindEp);
			for (int i = 0; i < points.Length; i++)
			{
				ExfiltrationPoint exfiltrationPoint = points[i];
				ExitTimerPanel exitTimerPanel = UnityEngine.Object.Instantiate<ExitTimerPanel>(this._timerPanelTemplate, this._container);
				exitTimerPanel.Show(EFTDateTimeClass.UtcNow.AddSeconds((double)(exfiltrationPoint.Settings.MaxTime * 60f)), side, i + 1, this.stringBuilder_0, true, this.ProfileId, exfiltrationPoint, false);
				this.dictionary_0.Add(exfiltrationPoint.Settings.Name, exitTimerPanel);
			}
			foreach (SecretExfiltrationPoint secretExfiltrationPoint in secretPoints)
			{
				ExitTimerPanel exitTimerPanel2 = UnityEngine.Object.Instantiate<ExitTimerPanel>(this._timerPanelTemplate, this._container);
				exitTimerPanel2.Show(EFTDateTimeClass.UtcNow.AddSeconds((double)(secretExfiltrationPoint.Settings.MaxTime * 60f)), side, points.Length + 1, this.stringBuilder_0, true, this.ProfileId, secretExfiltrationPoint, false);
				this.dictionary_0.Add(secretExfiltrationPoint.Settings.Name, exitTimerPanel2);
			}
			this._mainDescription.anchoredPosition = Vector3.zero;
			this._timersPanel.anchoredPosition = Vector3.zero;
			this._timersPanel.pivot = new Vector2(1f, 0f);
			foreach (SecretExfiltrationPoint secretExfiltrationPoint2 in secretPoints)
			{
				this.dictionary_0[secretExfiltrationPoint2.Settings.Name].HideGameObject();
			}
			this.bool_2 = BufferZoneControllerClass.Instance.IsBufferZoneExists;
			if (this.bool_2)
			{
				this.exitTimerPanel_0 = UnityEngine.Object.Instantiate<ExitTimerPanel>(this._bufferZoneTimerPanelTemplate, this._container);
				BufferZoneControllerClass instance = BufferZoneControllerClass.Instance;
				this.exitTimerPanel_0.Show(EFTDateTimeClass.UtcNow.AddSeconds((double)instance.GetPlayerBufferZoneUsageTimeLeft(this.ProfileId)), side, points.Length + 1, this.stringBuilder_0, true, this.ProfileId, null, false);
				this.action_1 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3557>(new Action<GClass3557>(this.method_1));
				this.dictionary_0.Add("Buffer Zone Timer", this.exitTimerPanel_0);
				if (!this.bool_0)
				{
					this.dictionary_0["Buffer Zone Timer"].HideGameObject();
				}
			}
			if (Singleton<BackendConfigSettingsClass>.Instance.EventSettings.EventActive && this._eventTimerTemplate != null)
			{
				this.customTimerPanel_0 = UnityEngine.Object.Instantiate<CustomTimerPanel>(this._eventTimerTemplate, this._container);
				this.dictionary_2.Add("EventTimer", this.customTimerPanel_0);
				this.customTimerPanel_0.HideGameObject();
			}
			BTRControllerClass btrController = Singleton<GameWorld>.Instance.BtrController;
			if (btrController != null && !this.dictionary_2.ContainsKey("BtrTimer"))
			{
				this.customTimerPanel_1 = UnityEngine.Object.Instantiate<CustomTimerPanel>(this._btrTimerTemplate, this._container);
				this.dictionary_2.Add("BtrTimer", this.customTimerPanel_1);
				this.customTimerPanel_1.Show(EFTDateTimeClass.UtcNow, this.stringBuilder_0);
				this.customTimerPanel_1.HideGameObject();
				this.action_0 = GlobalEventHandlerClass.Instance.SubscribeOnEvent<GClass3556>(new Action<GClass3556>(this.method_2));
				@class.btrView = btrController.BtrView;
				if (@class.btrView != null)
				{
					@class.btrView.OnStateChanged += this.method_0;
					this.method_0(@class.btrView.BtrState);
					this.UI.AddDisposable(new Action(@class.method_0));
				}
			}
			this.ShowTimer(true, false);
		}

		// Token: 0x0600E92D RID: 59693 RVA: 0x005B5BB4 File Offset: 0x005B3DB4
		public void SetTransits(IEnumerable<TransitPoint> transitPoints, bool eventPlayer)
		{
			foreach (TransitPoint transitPoint in transitPoints)
			{
				TransitTimerPanel transitTimerPanel;
				if (this.dictionary_1.TryGetValue(transitPoint.Description, out transitTimerPanel))
				{
					if (transitPoint.parameters.events && eventPlayer)
					{
						if (transitPoint.parameters.eventsEnable)
						{
							transitTimerPanel.SetTimer(transitPoint, EFTDateTimeClass.UtcNow.AddSeconds((double)transitPoint.parameters.activateAfterSec), this.stringBuilder_0, true);
						}
						else
						{
							transitTimerPanel.SetPausedTimer(TimeSpan.FromSeconds((double)transitPoint.parameters.activateAfterSec));
						}
					}
				}
				else if (!transitPoint.parameters.events || eventPlayer)
				{
					TransitTimerPanel transitTimerPanel2 = UnityEngine.Object.Instantiate<TransitTimerPanel>(this._transitTimerTemplate, this._container);
					if (transitPoint.parameters.events)
					{
						if (eventPlayer)
						{
							if (transitPoint.parameters.eventsEnable)
							{
								transitTimerPanel2.SetTimer(transitPoint, EFTDateTimeClass.UtcNow.AddSeconds((double)transitPoint.parameters.activateAfterSec), this.stringBuilder_0, true);
							}
							else
							{
								transitTimerPanel2.SetLockedTimer(transitPoint, this.stringBuilder_0, true);
							}
						}
					}
					else
					{
						transitTimerPanel2.SetTimer(transitPoint, EFTDateTimeClass.UtcNow.AddSeconds((double)transitPoint.parameters.activateAfterSec), this.stringBuilder_0, false);
					}
					this.dictionary_1.Add(transitPoint.Description, transitTimerPanel2);
				}
			}
		}

		// Token: 0x0600E92E RID: 59694 RVA: 0x005B5D3C File Offset: 0x005B3F3C
		public void method_0(EBtrState btrState)
		{
			if (!this.bool_3)
			{
				return;
			}
			this.SetBtrTimerText(btrState.LocalizedEnum(null));
			float num = 0f;
			if (btrState == EBtrState.Stop || btrState == EBtrState.StopPaid)
			{
				num = (float)Singleton<GameWorld>.Instance.BtrController.BtrView.TimeToEndPause;
			}
			this.ShowBtrTimer(EFTDateTimeClass.UtcNow.AddSeconds((double)num));
		}

		// Token: 0x0600E92F RID: 59695 RVA: 0x00213A85 File Offset: 0x00211C85
		public void SetEventTimerText(string text)
		{
			this.ShowTimer(true, true);
			if (this.customTimerPanel_0 != null)
			{
				this.customTimerPanel_0.SetTimerCaption(text);
			}
		}

		// Token: 0x0600E930 RID: 59696 RVA: 0x00213AA9 File Offset: 0x00211CA9
		public void SetBtrTimerText(string text)
		{
			this.SwitchTimers("BtrTimer", true);
			this.ShowTimer(true, false);
			if (this.customTimerPanel_1 != null)
			{
				this.customTimerPanel_1.SetTimerCaption(text);
			}
		}

		// Token: 0x0600E931 RID: 59697 RVA: 0x005B5D98 File Offset: 0x005B3F98
		public void ShowBtrTimer(DateTime dateTime = default(DateTime))
		{
			if (dateTime != default(DateTime) && this.customTimerPanel_1 != null)
			{
				this.customTimerPanel_1.Show(dateTime, this.stringBuilder_0);
			}
		}

		// Token: 0x0600E932 RID: 59698 RVA: 0x005B5DD8 File Offset: 0x005B3FD8
		public void ShowEventTimer(DateTime dateTime = default(DateTime))
		{
			if (dateTime != default(DateTime) && this.customTimerPanel_0 != null)
			{
				this.customTimerPanel_0.Show(dateTime, this.stringBuilder_0);
			}
		}

		// Token: 0x0600E933 RID: 59699 RVA: 0x00213AD9 File Offset: 0x00211CD9
		public void method_1(GClass3557 invokedEvent)
		{
			this.bool_0 = invokedEvent.InsideZone;
			if (invokedEvent.AfterReconnect && this.bool_0)
			{
				this.exitTimerPanel_0.ShowGameObject();
			}
		}

		// Token: 0x0600E934 RID: 59700 RVA: 0x00213B02 File Offset: 0x00211D02
		public void method_2(GClass3556 invokedEvent)
		{
			this.bool_3 = invokedEvent.InsideZone;
			if (this.bool_3)
			{
				this.method_0(Singleton<GameWorld>.Instance.BtrController.BtrView.BtrState);
				return;
			}
			this.customTimerPanel_1.HideGameObject();
		}

		// Token: 0x0600E935 RID: 59701 RVA: 0x005B5E18 File Offset: 0x005B4018
		public void SwitchTimers([CanBeNull] string pointName, bool showOnePoint)
		{
			if (showOnePoint)
			{
				foreach (KeyValuePair<string, ExitTimerPanel> keyValuePair in this.dictionary_0)
				{
					keyValuePair.Value.HideGameObject();
				}
				ExitTimerPanel exitTimerPanel;
				if (this.dictionary_0.TryGetValue(pointName, out exitTimerPanel))
				{
					exitTimerPanel.UpdateVisitedStatus();
					exitTimerPanel.ShowGameObject();
				}
				foreach (KeyValuePair<string, CustomTimerPanel> keyValuePair2 in this.dictionary_2)
				{
					keyValuePair2.Value.HideGameObject();
				}
				CustomTimerPanel customTimerPanel;
				if (this.dictionary_2.TryGetValue(pointName, out customTimerPanel))
				{
					customTimerPanel.ShowGameObject();
				}
				foreach (KeyValuePair<string, TransitTimerPanel> keyValuePair3 in this.dictionary_1)
				{
					keyValuePair3.Value.HideGameObject();
				}
				TransitTimerPanel transitTimerPanel;
				if (this.dictionary_1.TryGetValue(pointName, out transitTimerPanel))
				{
					transitTimerPanel.ShowGameObject();
					return;
				}
			}
			else
			{
				foreach (KeyValuePair<string, ExitTimerPanel> keyValuePair4 in this.dictionary_0)
				{
					string text;
					ExitTimerPanel exitTimerPanel2;
					keyValuePair4.Deconstruct(out text, out exitTimerPanel2);
					string a = text;
					ExitTimerPanel exitTimerPanel3 = exitTimerPanel2;
					if (a == "Buffer Zone Timer")
					{
						exitTimerPanel3.gameObject.SetActive(this.bool_0);
					}
					else
					{
						exitTimerPanel3.UpdateVisitedStatus();
						if (exitTimerPanel3.CanBeShown)
						{
							exitTimerPanel3.ShowGameObject();
						}
					}
				}
				foreach (KeyValuePair<string, CustomTimerPanel> keyValuePair5 in this.dictionary_2)
				{
					string text;
					CustomTimerPanel customTimerPanel2;
					keyValuePair5.Deconstruct(out text, out customTimerPanel2);
					string a2 = text;
					CustomTimerPanel customTimerPanel3 = customTimerPanel2;
					if (a2 == "BtrTimer")
					{
						customTimerPanel3.gameObject.SetActive(this.bool_3);
					}
					else
					{
						customTimerPanel3.ShowGameObject();
					}
				}
				foreach (KeyValuePair<string, TransitTimerPanel> keyValuePair6 in this.dictionary_1)
				{
					string text;
					TransitTimerPanel transitTimerPanel2;
					keyValuePair6.Deconstruct(out text, out transitTimerPanel2);
					transitTimerPanel2.ShowGameObject();
				}
			}
		}

		// Token: 0x0600E936 RID: 59702 RVA: 0x005B60A4 File Offset: 0x005B42A4
		public void ForceUpdateExfiltrationPointsVisitedStatus()
		{
			foreach (ExitTimerPanel exitTimerPanel in this.dictionary_0.Values)
			{
				exitTimerPanel.RedrawCurrentVisitedStatus();
			}
		}

		// Token: 0x0600E937 RID: 59703 RVA: 0x005B60FC File Offset: 0x005B42FC
		public void ForceLockedStatus()
		{
			foreach (ExitTimerPanel exitTimerPanel in this.dictionary_0.Values)
			{
				exitTimerPanel.ForceLockedStatus();
			}
		}

		// Token: 0x0600E938 RID: 59704 RVA: 0x005B6154 File Offset: 0x005B4354
		public void ForceNotVisitedStatus()
		{
			foreach (ExitTimerPanel exitTimerPanel in this.dictionary_0.Values)
			{
				exitTimerPanel.SetVisitedStatus(ExitTimerPanel.EVisitedStatus.NotVisited);
			}
		}

		// Token: 0x0600E939 RID: 59705 RVA: 0x005B61AC File Offset: 0x005B43AC
		public void UpdateExfiltrationTimers(ExfiltrationPoint point, bool availability, bool contains, bool initial, float time, EExfiltrationStatus status)
		{
			string name = point.Settings.Name;
			if (!this.dictionary_0.ContainsKey(name))
			{
				return;
			}
			bool flag;
			if ((flag = (point is SecretExfiltrationPoint)) && status == EExfiltrationStatus.Hidden)
			{
				return;
			}
			if (!this.dictionary_0[name].IsVisible && flag && point.Status != EExfiltrationStatus.Hidden)
			{
				this.dictionary_0[name].Show(EFTDateTimeClass.UtcNow.AddSeconds((double)time), this.eplayerSide_0, -1, this.stringBuilder_0, false, this.ProfileId, point, false);
			}
			if (availability || time < 0f)
			{
				this.dictionary_0[name].Show(EFTDateTimeClass.UtcNow.AddSeconds((double)time), this.eplayerSide_0, this.dictionary_0.Keys.ToList<string>().IndexOf(name) + 1, this.stringBuilder_0, false, this.ProfileId, point, false);
			}
			if (contains)
			{
				this.BlinkPointTimer(name, availability ? new Color32(115, 175, 3, 200) : new Color32(154, 10, 7, 200));
			}
			if (!initial)
			{
				this.dictionary_0[name].SetVisitedStatus((status != EExfiltrationStatus.NotPresent) ? ExitTimerPanel.EVisitedStatus.Visited : ExitTimerPanel.EVisitedStatus.Locked);
			}
		}

		// Token: 0x0600E93A RID: 59706 RVA: 0x005B62F0 File Offset: 0x005B44F0
		public void BlinkPointTimer(string point, Color color)
		{
			if (this.coroutine_2 != null)
			{
				base.StopCoroutine(this.coroutine_2);
				this.coroutine_2 = null;
			}
			this.ShowTimer(true, false);
			this.coroutine_2 = base.StartCoroutine(this.method_3(this.dictionary_0[point], 4, color, 1f));
		}

		// Token: 0x0600E93B RID: 59707 RVA: 0x00213B3E File Offset: 0x00211D3E
		public void SetMainTimerState(string pointName, EMainTimerState status)
		{
			this._mainTimerPanel.SetState(status);
			if (this.dictionary_0.ContainsKey(pointName))
			{
				this.dictionary_0[pointName].SetTimerColor(status);
			}
		}

		// Token: 0x0600E93C RID: 59708 RVA: 0x005B6348 File Offset: 0x005B4548
		public void ShowTimer(bool showExits, bool updateExits = false)
		{
			if (showExits)
			{
				if (updateExits)
				{
					this.SwitchTimers(null, false);
				}
				if (this.coroutine_1 != null)
				{
					base.StopCoroutine(this.coroutine_1);
				}
				if (this.coroutine_0 != null)
				{
					base.StopCoroutine(this.coroutine_0);
				}
				this.coroutine_1 = null;
				this.coroutine_0 = base.StartCoroutine(this.method_5());
				if (!this.bool_1 && this.bool_2)
				{
					this.exitTimerPanel_0.transform.SetParent(this._container);
					return;
				}
			}
			else
			{
				if (this._mainTimerPanel.ForcePull)
				{
					return;
				}
				if (this.coroutine_0 != null)
				{
					return;
				}
				if (this.coroutine_1 != null)
				{
					base.StopCoroutine(this.coroutine_1);
				}
				this.coroutine_1 = base.StartCoroutine(this.method_4());
			}
		}

		// Token: 0x0600E93D RID: 59709 RVA: 0x00213B6C File Offset: 0x00211D6C
		public IEnumerator method_3(ExitTimerPanel panel, int count, Color color, float delay = 0f)
		{
			ExtractionTimersPanel.Class2794 @class = new ExtractionTimersPanel.Class2794(0);
			@class.extractionTimersPanel_0 = this;
			@class.panel = panel;
			@class.count = count;
			@class.color = color;
			@class.delay = delay;
			return @class;
		}

		// Token: 0x0600E93E RID: 59710 RVA: 0x00213B98 File Offset: 0x00211D98
		public IEnumerator method_4()
		{
			this._mainTimerPanel.DisplayTimer();
			yield return new WaitForSeconds(3f);
			yield return this._mainTimerPanel.Co_HideTimer(new Action(this.method_8));
			yield break;
		}

		// Token: 0x0600E93F RID: 59711 RVA: 0x00213BA7 File Offset: 0x00211DA7
		public IEnumerator method_5()
		{
			this._mainTimerPanel.DisplayTimer();
			this._timersPanel.gameObject.SetActive(true);
			LayoutRebuilder.ForceRebuildLayoutImmediate(this._timersPanel);
			Rect rect = this._container.rect;
			rect.width -= 143f;
			base.StartCoroutine(this.method_6(this._mainDescription, new Vector3(-rect.width, 0f, 0f)));
			yield return new WaitForSeconds(1f);
			yield return this.method_7(this._timersPanel, Vector2.one);
			yield return new WaitForSeconds(5f);
			base.StartCoroutine(this.method_7(this._timersPanel, new Vector2(1f, 0f)));
			yield return new WaitForSeconds(0.5f);
			yield return this.method_6(this._mainDescription, Vector3.zero);
			yield return this._mainTimerPanel.Co_HideTimer(new Action(this.method_9));
			yield break;
		}

		// Token: 0x0600E940 RID: 59712 RVA: 0x00213BB6 File Offset: 0x00211DB6
		public IEnumerator method_6(RectTransform panel, Vector3 to)
		{
			ExtractionTimersPanel.Class2795 @class = new ExtractionTimersPanel.Class2795(0);
			@class.extractionTimersPanel_0 = this;
			@class.panel = panel;
			@class.to = to;
			return @class;
		}

		// Token: 0x0600E941 RID: 59713 RVA: 0x00213BD3 File Offset: 0x00211DD3
		public IEnumerator method_7(RectTransform panel, Vector2 to)
		{
			ExtractionTimersPanel.Class2796 @class = new ExtractionTimersPanel.Class2796(0);
			@class.extractionTimersPanel_0 = this;
			@class.panel = panel;
			@class.to = to;
			return @class;
		}

		// Token: 0x0600E942 RID: 59714 RVA: 0x00213BF0 File Offset: 0x00211DF0
		public void Hide()
		{
			if (this.canvasGroup_0 != null)
			{
				this.canvasGroup_0.alpha = 0f;
			}
		}

		// Token: 0x0600E943 RID: 59715 RVA: 0x00213C10 File Offset: 0x00211E10
		public void Reveal()
		{
			if (this.canvasGroup_0 != null)
			{
				this.canvasGroup_0.alpha = 1f;
			}
		}

		// Token: 0x0600E944 RID: 59716 RVA: 0x005B6408 File Offset: 0x005B4608
		public override void Close()
		{
			foreach (KeyValuePair<string, ExitTimerPanel> keyValuePair in this.dictionary_0)
			{
				keyValuePair.Value.Close();
			}
			this.dictionary_0.Clear();
			this.dictionary_1.Clear();
			this._mainTimerPanel.Close();
			base.Close();
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this.action_0 = null;
			Action action2 = this.action_1;
			if (action2 != null)
			{
				action2();
			}
			this.action_1 = null;
		}

		// Token: 0x0600E946 RID: 59718 RVA: 0x00213C64 File Offset: 0x00211E64
		[CompilerGenerated]
		public void method_8()
		{
			this.coroutine_0 = null;
		}

		// Token: 0x0600E947 RID: 59719 RVA: 0x00213C6D File Offset: 0x00211E6D
		[CompilerGenerated]
		public void method_9()
		{
			this.coroutine_0 = null;
			this._timersPanel.gameObject.SetActive(false);
		}

		// Token: 0x0400B0B5 RID: 45237
		private const string string_0 = "00:00:00";

		// Token: 0x0400B0B6 RID: 45238
		private const string string_1 = "Buffer Zone Timer";

		// Token: 0x0400B0B7 RID: 45239
		private const string string_2 = "BtrTimer";

		// Token: 0x0400B0B8 RID: 45240
		private const string string_3 = "EventTimer";

		// Token: 0x0400B0B9 RID: 45241
		private const float float_0 = 143f;

		// Token: 0x0400B0BA RID: 45242
		private const int int_0 = 60;

		// Token: 0x0400B0BB RID: 45243
		[SerializeField]
		private AnimationCurve _inCurve;

		// Token: 0x0400B0BC RID: 45244
		[SerializeField]
		private float _animationSpeed = 1f;

		// Token: 0x0400B0BD RID: 45245
		[SerializeField]
		private RectTransform _mainDescription;

		// Token: 0x0400B0BE RID: 45246
		[SerializeField]
		private RectTransform _timersPanel;

		// Token: 0x0400B0BF RID: 45247
		[SerializeField]
		private MainTimerPanel _mainTimerPanel;

		// Token: 0x0400B0C0 RID: 45248
		[SerializeField]
		private ExitTimerPanel _timerPanelTemplate;

		// Token: 0x0400B0C1 RID: 45249
		[SerializeField]
		private RectTransform _container;

		// Token: 0x0400B0C2 RID: 45250
		[SerializeField]
		private ExitTimerPanel _bufferZoneTimerPanelTemplate;

		// Token: 0x0400B0C3 RID: 45251
		[SerializeField]
		private CustomTimerPanel _eventTimerTemplate;

		// Token: 0x0400B0C4 RID: 45252
		[SerializeField]
		private CustomTimerPanel _btrTimerTemplate;

		// Token: 0x0400B0C5 RID: 45253
		[SerializeField]
		private TransitTimerPanel _transitTimerTemplate;

		// Token: 0x0400B0C6 RID: 45254
		[SerializeField]
		private RectTransform _mainContainer;

		// Token: 0x0400B0C7 RID: 45255
		private ExitTimerPanel exitTimerPanel_0;

		// Token: 0x0400B0C8 RID: 45256
		private CustomTimerPanel customTimerPanel_0;

		// Token: 0x0400B0C9 RID: 45257
		private CustomTimerPanel customTimerPanel_1;

		// Token: 0x0400B0CA RID: 45258
		private readonly Dictionary<string, ExitTimerPanel> dictionary_0 = new Dictionary<string, ExitTimerPanel>();

		// Token: 0x0400B0CB RID: 45259
		private readonly Dictionary<string, TransitTimerPanel> dictionary_1 = new Dictionary<string, TransitTimerPanel>();

		// Token: 0x0400B0CC RID: 45260
		private readonly Dictionary<string, CustomTimerPanel> dictionary_2 = new Dictionary<string, CustomTimerPanel>();

		// Token: 0x0400B0CD RID: 45261
		private StringBuilder stringBuilder_0;

		// Token: 0x0400B0CE RID: 45262
		private Coroutine coroutine_0;

		// Token: 0x0400B0CF RID: 45263
		private Coroutine coroutine_1;

		// Token: 0x0400B0D0 RID: 45264
		private Coroutine coroutine_2;

		// Token: 0x0400B0D1 RID: 45265
		private CanvasGroup canvasGroup_0;

		// Token: 0x0400B0D2 RID: 45266
		private DateTime dateTime_0;

		// Token: 0x0400B0D3 RID: 45267
		private EPlayerSide eplayerSide_0;

		// Token: 0x0400B0D4 RID: 45268
		private bool bool_0;

		// Token: 0x0400B0D5 RID: 45269
		private bool bool_1;

		// Token: 0x0400B0D6 RID: 45270
		private bool bool_2;

		// Token: 0x0400B0D7 RID: 45271
		private Action action_0;

		// Token: 0x0400B0D8 RID: 45272
		private Action action_1;

		// Token: 0x0400B0D9 RID: 45273
		private bool bool_3;

		// Token: 0x0400B0DA RID: 45274
		[CompilerGenerated]
		private string string_4;

		// Token: 0x0200340B RID: 13323
		[CompilerGenerated]
		public class Class2793
		{
			// Token: 0x06014A66 RID: 84582 RVA: 0x0025833D File Offset: 0x0025653D
			public void method_0()
			{
				this.btrView.OnStateChanged -= this.extractionTimersPanel_0.method_0;
			}

			// Token: 0x0401153C RID: 70972
			public ExtractionTimersPanel extractionTimersPanel_0;

			// Token: 0x0401153D RID: 70973
			public BTRView btrView;
		}
	}
}
