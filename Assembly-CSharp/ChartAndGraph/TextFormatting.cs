using System;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using UnityEngine;

namespace ChartAndGraph
{
	// Token: 0x02000F0C RID: 3852
	[Serializable]
	public class TextFormatting : IInternalSettings
	{
		// Token: 0x17001102 RID: 4354
		// (get) Token: 0x060077FA RID: 30714 RVA: 0x001C87D7 File Offset: 0x001C69D7
		// (set) Token: 0x060077FB RID: 30715 RVA: 0x001C87DF File Offset: 0x001C69DF
		public string Suffix
		{
			get
			{
				return this.suffix;
			}
			set
			{
				this.suffix = value;
				this.RaiseOnUpdate();
			}
		}

		// Token: 0x17001103 RID: 4355
		// (get) Token: 0x060077FC RID: 30716 RVA: 0x001C87EE File Offset: 0x001C69EE
		// (set) Token: 0x060077FD RID: 30717 RVA: 0x001C87F6 File Offset: 0x001C69F6
		public string Prefix
		{
			get
			{
				return this.prefix;
			}
			set
			{
				this.prefix = value;
				this.RaiseOnUpdate();
			}
		}

		// Token: 0x1400018F RID: 399
		// (add) Token: 0x060077FE RID: 30718 RVA: 0x0046044C File Offset: 0x0045E64C
		// (remove) Token: 0x060077FF RID: 30719 RVA: 0x00460484 File Offset: 0x0045E684
		public event EventHandler Event_0
		{
			[CompilerGenerated]
			add
			{
				EventHandler eventHandler = this.OnDataUpdate;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.OnDataUpdate, value2, eventHandler2);
				}
				while (eventHandler != eventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				EventHandler eventHandler = this.OnDataUpdate;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.OnDataUpdate, value2, eventHandler2);
				}
				while (eventHandler != eventHandler2);
			}
		}

		// Token: 0x14000190 RID: 400
		// (add) Token: 0x06007800 RID: 30720 RVA: 0x004604BC File Offset: 0x0045E6BC
		// (remove) Token: 0x06007801 RID: 30721 RVA: 0x004604F4 File Offset: 0x0045E6F4
		public event EventHandler Event_1
		{
			[CompilerGenerated]
			add
			{
				EventHandler eventHandler = this.OnDataChanged;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.OnDataChanged, value2, eventHandler2);
				}
				while (eventHandler != eventHandler2);
			}
			[CompilerGenerated]
			remove
			{
				EventHandler eventHandler = this.OnDataChanged;
				EventHandler eventHandler2;
				do
				{
					eventHandler2 = eventHandler;
					EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
					eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.OnDataChanged, value2, eventHandler2);
				}
				while (eventHandler != eventHandler2);
			}
		}

		// Token: 0x06007802 RID: 30722 RVA: 0x001C8805 File Offset: 0x001C6A05
		public virtual void RaiseOnChanged()
		{
			if (this.OnDataChanged != null)
			{
				this.OnDataChanged(this, EventArgs.Empty);
			}
		}

		// Token: 0x06007803 RID: 30723 RVA: 0x001C8820 File Offset: 0x001C6A20
		public virtual void RaiseOnUpdate()
		{
			if (this.OnDataUpdate != null)
			{
				this.OnDataUpdate(this, EventArgs.Empty);
			}
		}

		// Token: 0x14000191 RID: 401
		// (add) Token: 0x06007804 RID: 30724 RVA: 0x001C883B File Offset: 0x001C6A3B
		// (remove) Token: 0x06007805 RID: 30725 RVA: 0x001C8844 File Offset: 0x001C6A44
		public event EventHandler InternalOnDataUpdate
		{
			add
			{
				this.Event_0 += value;
			}
			remove
			{
				this.Event_0 -= value;
			}
		}

		// Token: 0x14000192 RID: 402
		// (add) Token: 0x06007806 RID: 30726 RVA: 0x001C884D File Offset: 0x001C6A4D
		// (remove) Token: 0x06007807 RID: 30727 RVA: 0x001C8856 File Offset: 0x001C6A56
		public event EventHandler InternalOnDataChanged
		{
			add
			{
				this.Event_1 += value;
			}
			remove
			{
				this.Event_1 -= value;
			}
		}

		// Token: 0x06007808 RID: 30728 RVA: 0x0046052C File Offset: 0x0045E72C
		public static string smethod_0(string str, string category, string group)
		{
			if (!str.Contains("<?") && !str.Contains("\\n"))
			{
				return str;
			}
			return str.Replace("<?category>", category).Replace("<?group>", group).Replace("\\n", Environment.NewLine);
		}

		// Token: 0x06007809 RID: 30729 RVA: 0x001C885F File Offset: 0x001C6A5F
		public static void smethod_1(StringBuilder builder, string category, string group)
		{
			builder.Replace("<?category>", category).Replace("<?group>", group).Replace("\\n", Environment.NewLine);
		}

		// Token: 0x0600780A RID: 30730 RVA: 0x001C8888 File Offset: 0x001C6A88
		public static string smethod_2(string str)
		{
			if (!string.IsNullOrEmpty(str))
			{
				return str;
			}
			return "";
		}

		// Token: 0x0600780B RID: 30731 RVA: 0x001C8899 File Offset: 0x001C6A99
		public void Format(StringBuilder builder, string data, string category, string group)
		{
			builder.Length = 0;
			builder.Append(TextFormatting.smethod_2(this.Prefix));
			builder.Append(data);
			builder.Append(TextFormatting.smethod_2(this.Suffix));
			TextFormatting.smethod_1(builder, category, group);
		}

		// Token: 0x0600780C RID: 30732 RVA: 0x001C88D7 File Offset: 0x001C6AD7
		public string Format(string data, string category, string group)
		{
			return TextFormatting.smethod_0(TextFormatting.smethod_2(this.Prefix) + data + TextFormatting.smethod_2(this.Suffix), category, group);
		}

		// Token: 0x040065B1 RID: 26033
		[SerializeField]
		public string prefix = "";

		// Token: 0x040065B2 RID: 26034
		[SerializeField]
		public string suffix = "";

		// Token: 0x040065B3 RID: 26035
		[CompilerGenerated]
		private EventHandler OnDataUpdate;

		// Token: 0x040065B4 RID: 26036
		[CompilerGenerated]
		private EventHandler OnDataChanged;
	}
}
