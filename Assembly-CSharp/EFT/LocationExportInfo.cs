using System;
using UnityEngine;

namespace EFT
{
	// Token: 0x02001095 RID: 4245
	public class LocationExportInfo : MonoBehaviour
	{
		// Token: 0x170013D9 RID: 5081
		// (get) Token: 0x060084AF RID: 33967 RVA: 0x001D063A File Offset: 0x001CE83A
		// (set) Token: 0x060084B0 RID: 33968 RVA: 0x001D0648 File Offset: 0x001CE848
		public DateTime DateTime
		{
			get
			{
				return EFTDateTimeClass.LocalDateTimeFromUnixTime((double)this._unixDateTime);
			}
			set
			{
				this._unixDateTime = (long)value.ToUniversalTime().ToUnixTime();
			}
		}

		// Token: 0x04006ECE RID: 28366
		[SerializeField]
		public long _unixDateTime;
	}
}
