using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Gameplay
{
	public class CanvasController: MonoBehaviour
	{
		[SerializeField] GameObject home;
		[SerializeField] GameObject hud;
		[SerializeField] GameObject pause;
		[SerializeField] GameObject confirmation;
		[SerializeField] TMP_Text confirmTitle;
		[SerializeField] TMP_Text confirmMessage;
		[SerializeField] TMP_Text confirmAction;
		[SerializeField] GameObject defeat;
		[SerializeField] TMP_Text results;
		[SerializeField] TMP_Text score;
		[SerializeField] TMP_Text multiplier;
		[SerializeField] TMP_Text round;
		[SerializeField] TMP_Text remaining;

		internal bool Confirming => confirmation.activeSelf;
		internal bool ShowingDefeat => defeat.activeSelf;

		static void FocusFirstButton(GameObject panel)
		{
			panel.GetComponentInChildren<Button>()?.Select();
		}

		internal void HideHud() => hud.SetActive(false);

		internal void ShowPause(bool show)
		{
			hud.SetActive(!show);
			pause.SetActive(show);
			confirmation.SetActive(false);
			if (show) FocusFirstButton(pause);
		}

		internal void ShowConfirmation(bool show, bool quit)
		{
			GameObject previous = quit ? home : pause;
			confirmTitle.text = quit ? "¿SALIR DEL JUEGO?" : "¿VOLVER AL INICIO?";
			confirmMessage.text = quit ? "Se cerrará Maest Irae." : "Perderás el progreso de esta partida.";
			confirmAction.text = quit ? "SALIR" : "VOLVER AL INICIO";
			previous.SetActive(!show);
			confirmation.SetActive(show);
			FocusFirstButton(show ? confirmation : previous);
		}

		internal void ShowDefeat(int finalRound, int finalScore)
		{
			hud.SetActive(false);
			home.SetActive(false);
			pause.SetActive(false);
			confirmation.SetActive(false);
			results.text = $"Ronda {finalRound}     /     {finalScore} puntos";
			defeat.SetActive(true);
			FocusFirstButton(defeat);
		}

		internal void InitialDisplay(int round, int remaining)
		{
			home.SetActive(false);
			hud.SetActive(true);
			if (this.round) this.round.text = round.ToString();
			if (this.remaining) this.remaining.text = remaining.ToString();
		}

		internal void UpdateRemining(int count) { if (remaining) remaining.text = count.ToString(); }

		internal void UpdateScore(int score, float multiplier)
		{
			if (this.score) this.score.text = score.ToString();
			UpdateMultiplier(multiplier);
		}
		internal void UpdateMultiplier(float multiplier) { if (this.multiplier) this.multiplier.text = $"×{multiplier:0.##}"; }
	}
}
