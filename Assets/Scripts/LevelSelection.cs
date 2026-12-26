// dnSpy decompiler from Assembly-CSharp.dll class: LevelSelection
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelection : MonoBehaviour
{
	private void Start()
	{
		Time.timeScale = 1f;
		this.sound = PlayerPrefs.GetInt("Sound");
		if (this.sound == 0)
		{
			this.audiosource.GetComponent<AudioSource>().enabled = false;
		}
		if (this.sound == 1)
		{
			this.audiosource.GetComponent<AudioSource>().enabled = true;
		}
		this.lastno = 0;
		int num = PlayerPrefs.GetInt("UnlockLevels");
		if (num == 0)
		{
			num = 1;
			PlayerPrefs.SetInt("UnlockLevels", 1);
		}
		if (num >= 4)
		{
			num = 4;
			PlayerPrefs.SetInt("UnlockLevels", 4);
		}
		for (int i = 0; i < num; i++)
		{
			this.Level[i].transform.GetChild(0).gameObject.SetActive(false);
		}
	}

	private void Update()
	{
	}

	public void onBack()
	{
		this.Loading.SetActive(true);
		SceneManager.LoadScene("MainMenu");
	}

	public void OnLevelSelect(int no)
	{
		if (!this.Level[no - 1].transform.GetChild(0).gameObject.activeInHierarchy)
		{
			if (this.lastno != 0)
			{
				this.lastno--;
			}
			this.lastno = no;
			this.Loading.SetActive(true);
			PlayerPrefs.SetInt("LevelNo", this.lastno);
			base.Invoke("Delay", 3f);
		}
	}

	private void Delay()
	{
		SceneManager.LoadScene("GamePlay");
	}

	public GameObject[] Level;

	private int lastno;

	public GameObject Loading;

	private int sound;

	public GameObject audiosource;
}
