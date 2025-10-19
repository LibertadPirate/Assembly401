using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EFT
{
	// Token: 0x0200121F RID: 4639
	public class EntryPoint : MonoBehaviour
	{
		// Token: 0x060091BE RID: 37310 RVA: 0x004B248C File Offset: 0x004B068C
		public void Awake()
		{
			string selectedGame = new GClass2300().SelectedGame;
			if (selectedGame == "eft")
			{
				SceneManager.LoadScene(SceneResourceKeyAbstractClass.EftMainScene.rcid);
				return;
			}
			if (!(selectedGame == "arena"))
			{
				return;
			}
			SceneManager.LoadScene(SceneResourceKeyAbstractClass.ArenMainScene.rcid);
		}
	}
}
