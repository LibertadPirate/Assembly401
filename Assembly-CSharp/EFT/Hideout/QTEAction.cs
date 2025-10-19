using System;
using System.Threading.Tasks;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001475 RID: 5237
	public abstract class QTEAction : MonoBehaviour
	{
		// Token: 0x0600A7EF RID: 42991
		public abstract Task<bool> StartAction(QuickTimeEvent quickTimeEvent);

		// Token: 0x0600A7F0 RID: 42992 RVA: 0x001E7A9F File Offset: 0x001E5C9F
		public QTEAction()
		{
		}
	}
}
