using System;
using UnityEngine;

namespace FlyingWormConsole3
{
	// Token: 0x02000DF9 RID: 3577
	public class ConsoleProRemoteServer : MonoBehaviour
	{
		// Token: 0x06006ED8 RID: 28376 RVA: 0x001C1EFB File Offset: 0x001C00FB
		public void Awake()
		{
			Debug.Log("Console Pro Remote Server is disabled in release mode, please use a Development build or define DEBUG to use it");
		}

		// Token: 0x040060D1 RID: 24785
		public bool useNATPunch;

		// Token: 0x040060D2 RID: 24786
		public int port = 51000;
	}
}
