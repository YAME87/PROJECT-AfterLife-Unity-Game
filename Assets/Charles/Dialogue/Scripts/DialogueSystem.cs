using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
namespace Charles.Dialogue {
[Serializable] public class DialogueLine { public string speaker; [TextArea(2,12)] public string text; public string cue; public string voice; }
[Serializable] public class DialogueSequence { public string id; public string title; public DialogueLine[] lines; }
[Serializable] public class DialogueData { public DialogueSequence[] sequences; }
[Serializable] public class DialogueVoice { public string key; public AudioClip clip; }
[Serializable] public class DialogueStringEvent:UnityEvent<string>{}
public class DialogueSystem:MonoBehaviour {
 public TextAsset data; public GameObject panel; public TMP_Text speakerText,bodyText,progressText,statusText;
 public DialogueStringEvent started=new DialogueStringEvent(),completed=new DialogueStringEvent(),cancelled=new DialogueStringEvent(),cueRequested=new DialogueStringEvent();
 public AudioSource voiceSource; public DialogueVoice[] voices=Array.Empty<DialogueVoice>();
 public bool IsPlaying=>sequence!=null;
 string Status { set { if(statusText!=null)statusText.text=value; } }
 DialogueSequence sequence; DialogueData library; int index;
 void Awake(){if(voiceSource==null)voiceSource=gameObject.AddComponent<AudioSource>();voiceSource.playOnAwake=false;voiceSource.spatialBlend=0;voiceSource.ignoreListenerPause=true;sequence=null;index=0;library=JsonUtility.FromJson<DialogueData>(data.text);panel.SetActive(false);}
 void Update(){if(IsPlaying && Keyboard.current!=null && Keyboard.current.spaceKey.wasPressedThisFrame) Advance();}
 public bool Play(string id){if(IsPlaying)return false;var next=Array.Find(library.sequences,s=>s.id==id);if(next==null || next.lines.Length==0)return false;sequence=next;index=0;panel.SetActive(true);started.Invoke(id);if(sequence!=null)ShowLine();return true;}
 public void DemoPlay(string id){if(!Play(id))Status="Finish or close the current dialogue first.";}
 public void Advance(){if(!IsPlaying)return;StopVoice();if(++index>=sequence.lines.Length){var id=sequence.id;sequence=null;panel.SetActive(false);Status="COMPLETED: "+id;completed.Invoke(id);}else ShowLine();}
 public void Cancel(){if(!IsPlaying)return;StopVoice();var id=sequence.id;sequence=null;panel.SetActive(false);Status="CANCELLED: "+id;cancelled.Invoke(id);}
 void StopVoice(){if(voiceSource!=null){voiceSource.Stop();voiceSource.clip=null;}}
 void OnDisable(){StopVoice();}
 void ShowLine(){StopVoice();var line=sequence.lines[index];var voice=Array.Find(voices,v=>v.key==line.voice);if(voice!=null && voice.clip!=null){voiceSource.clip=voice.clip;if(Application.isPlaying)voiceSource.Play();}speakerText.text=line.speaker;bodyText.text=line.text;progressText.text=$"{index+1} / {sequence.lines.Length}   SPACE / NEXT";Status=string.IsNullOrEmpty(line.cue)?"PLAYING: "+sequence.id:"SCENE CUE: "+line.cue;if(!string.IsNullOrEmpty(line.cue))cueRequested.Invoke(line.cue);}
}
}
