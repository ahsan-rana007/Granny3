// dnSpy decompiler from Assembly-CSharp.dll class: GameManager
using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
	public static GameManager instance
	{
		get
		{
			if (GameManager._Obj == null)
			{
				GameManager._Obj = (UnityEngine.Object.FindObjectOfType(typeof(GameManager)) as GameManager);
				if (GameManager._Obj == null)
				{
					GameObject gameObject = new GameObject("GameManager");
					GameManager._Obj = gameObject.AddComponent<GameManager>();
				}
			}
			return GameManager._Obj;
		}
	}

	public void Awake()
	{
		Time.timeScale = 1f;
		this.soundss = PlayerPrefs.GetInt("Sound");
		if (this.soundss == 0)
		{
			this.audiosource[0].GetComponent<AudioSource>().enabled = false;
			this.audiosource[1].GetComponent<AudioSource>().enabled = false;
		}
		if (this.soundss == 1)
		{
			this.audiosource[0].GetComponent<AudioSource>().enabled = true;
			this.audiosource[1].GetComponent<AudioSource>().enabled = true;
		}
		this.quality = PlayerPrefs.GetInt("qualitylvl");
		this.interstitial = UnityEngine.Object.FindObjectOfType<AdScript>();
		if (GameManager._Obj == null)
		{
			GameManager._Obj = base.gameObject.GetComponent<GameManager>();
		}
		else if (this != GameManager._Obj)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		QualitySettings.SetQualityLevel(this.quality);
		this.uservalue = PlayerPrefs.GetInt("LevelNo");
		UnityEngine.Debug.Log(this.uservalue);
		this.levelsActive();
	}

	private void Start()
	{
		this.CutSceneCam[0].SetActive(false);
	}

	private void Update()
	{
	}

	private void L1_cutsceneEnd()
	{
		this.text1.SetActive(true);
		this.CutSceneCam[0].SetActive(false);
		this.controlls.SetActive(true);
		this.Player.SetActive(true);
		this.Plusmark.SetActive(true);
		this.Player.transform.position = this.Level_start_point[0].transform.position;
		this.Player.transform.rotation = this.Level_start_point[0].transform.rotation;
	}

	private void L2_cutsceneEnd()
	{
		this.text2.SetActive(true);
		this.Levels[1].transform.GetChild(0).gameObject.SetActive(false);
		this.controlls.SetActive(true);
		this.Player.SetActive(true);
		this.Plusmark.SetActive(true);
		this.Player.transform.position = this.Level_start_point[1].transform.position;
		this.Player.transform.rotation = this.Level_start_point[1].transform.rotation;
	}

	private void L3_cutsceneEnd()
	{
		this.text3.SetActive(true);
		this.Levels[2].transform.GetChild(0).gameObject.SetActive(false);
		this.controlls.SetActive(true);
		this.Player.SetActive(true);
		this.Plusmark.SetActive(true);
		this.Player.transform.position = this.Level_start_point[2].transform.position;
		this.Player.transform.rotation = this.Level_start_point[2].transform.rotation;
	}

	private void L4_cutsceneEnd()
	{
		this.text4.SetActive(true);
		this.Levels[3].transform.GetChild(0).gameObject.SetActive(false);
		this.controlls.SetActive(true);
		this.Player.SetActive(true);
		this.Plusmark.SetActive(true);
		this.Player.transform.position = this.Level_start_point[3].transform.position;
		this.Player.transform.rotation = this.Level_start_point[3].transform.rotation;
	}

	public void levelsActive()
	{
		if (this.uservalue == 1)
		{
			this.Objective.SetActive(true);
			this.Objective.transform.GetChild(0).gameObject.SetActive(true);
			Time.timeScale = 0f;
			this.Levels[0].SetActive(true);
			this.CutSceneCam[0].SetActive(false);
		}
		if (this.uservalue == 2)
		{
			this.Objective.SetActive(true);
			this.Objective.transform.GetChild(1).gameObject.SetActive(true);
			Time.timeScale = 0f;
			this.Levels[1].SetActive(true);
			this.Levels[1].transform.GetChild(0).gameObject.SetActive(true);
		}
		if (this.uservalue == 3)
		{
			this.Objective.SetActive(true);
			this.Objective.transform.GetChild(2).gameObject.SetActive(true);
			Time.timeScale = 0f;
			this.Levels[2].SetActive(true);
			this.Levels[2].transform.GetChild(0).gameObject.SetActive(true);
		}
		if (this.uservalue == 4)
		{
			this.Objective.SetActive(true);
			this.Objective.transform.GetChild(3).gameObject.SetActive(true);
			Time.timeScale = 0f;
			this.Levels[3].SetActive(true);
			this.Levels[3].transform.GetChild(0).gameObject.SetActive(true);
		}
	}

	public void Pause()
	{
		if (this.Pause_Dialouge_Box != null)
		{
			this.Pause_Dialouge_Box.SetActive(true);
			base.Invoke("PauseDelay", 0f);
		}
	}

	private void PauseDelay()
	{
		Time.timeScale = 0f;
	}

	public void Restart()
	{
		Time.timeScale = 1f;
		SceneManager.LoadScene("GamePlay");
	}

	public void Resume()
	{
		base.CancelInvoke("PauseDelay");
		Time.timeScale = 1f;
		this.Pause_Dialouge_Box.SetActive(false);
	}

	public void MainMenu()
	{
		Time.timeScale = 1f;
		SceneManager.LoadScene("MainMenu");
	}

	public void Next()
	{
		int @int = PlayerPrefs.GetInt("LevelNo");
		PlayerPrefs.SetInt("LevelNo", @int + 1);
		if (@int < 4)
		{
			SceneManager.LoadScene("GamePlay");
		}
		else
		{
			SceneManager.LoadScene("LevelSelection");
		}
	}

	public void onComplete()
	{
		int @int = PlayerPrefs.GetInt("UnlockLevels");
		if (@int < this.uservalue + 1)
		{
			PlayerPrefs.SetInt("UnlockLevels", this.uservalue + 1);
		}
		Time.timeScale = 0f;
		this.Level_Complete_Dialogbox.SetActive(true);
	}

	public void levelcomoletedilaouge()
	{
		if (this.Level_Complete_Dialogbox != null)
		{
			this.Level_Complete_Dialogbox.SetActive(true);
			Time.timeScale = 0f;
		}
	}

	public void LevelFail()
	{
		if (this.Level_Fail != null)
		{
			this.Level_Fail.SetActive(true);
			Time.timeScale = 0f;
		}
	}

	public void _ObjectiveOK()
	{
		this.Objective.SetActive(false);
		Time.timeScale = 1f;
	}

	public GameObject lobbyenemy;

	public GameObject L1_Enemy;

	public GameObject L3_Enemy;

	public GameObject L4_Enemy;

	public GameObject lobbyenemyStrtpoint;

	public GameObject L1_EnemyStrtpoint;

	public GameObject L3_EnemyStrtpoint;

	public GameObject L4_EnemyStrtpoint;

	public GameObject bloodimg;

	public GameObject Revive_Dialouge;

	public GameObject NoVideoAvailableDialogue;

	public GameObject Pause_Dialouge_Box;

	public GameObject Level_Complete_Dialogbox;

	public GameObject Level_Fail;

	public GameObject[] Level_start_point;

	public int uservalue;

	public GameObject[] Levels;

	public int temp;

	public GameObject Objective;

	public int quality;

	public GameObject Player;

	public GameObject Plusmark;

	public GameObject[] CutSceneCam;

	public GameObject controlls;

	public GameObject text1;

	public GameObject text2;

	public GameObject text3;

	public GameObject text4;

	public static GameManager _Obj;

	private AdScript interstitial;

	private int soundss;

	public GameObject[] audiosource;
}
