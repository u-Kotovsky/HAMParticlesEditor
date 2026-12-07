using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEngine;
using Debug = UnityEngine.Debug;
#if UNITY_EDITOR
using UnityEditor;
using Unity.EditorCoroutines.Editor;
#endif

namespace DataWriter
{
    public class DataWriter : MonoBehaviour
    {
        private static readonly int RecordTime = Shader.PropertyToID("_RecordTime");
        private static readonly int RecordDeltaTime = Shader.PropertyToID("_RecordDeltaTime");
        private static readonly int RecordLength = Shader.PropertyToID("RecordLength");
        private static readonly int RecordFPS = Shader.PropertyToID("RecordFPS");

        public bool isRecording;
        public Camera captureCamera;
        
        private float _recordTime;
        private float _recordTimeDelta;

        private string _pathToCaptureDir;
        //public string captureName = $"capture";
        
        public float targetFrameRate = 60.0f; // Frames per second
        public float targetLength = 10.0f; // seconds
        
        public int currentIteration;
        public int maxIterations;
    
        private void Setup()
        {
            // Set iteration counters
            currentIteration = 0;
            maxIterations = Mathf.FloorToInt(targetLength * targetFrameRate);
            
            // Set path
            //var targetCaptureFolderName = string.Empty;
            /*if (Directory.Exists(Path.Join(Application.dataPath, targetCaptureFolderName)))
            {
                // iterate folder name at the end
                if (targetCaptureFolderName.Contains(_separator))
                {
                    // TODO: more proper check on these names. or just use current date lol
                    var tags = targetCaptureFolderName.Split(_separator);
                    if (tags.Length > 2)
                    {
                        Debug.LogError($"There are more separators in the folder name." +
                                       $"Please use a different separator or a folder name.");
                        #if UNITY_EDITOR
                        EditorApplication.ExitPlaymode();
                        #endif
                        enabled = false;
                        return;
                    }

                    if (int.TryParse(tags[1], out var result))
                    {
                        targetCaptureFolderName = tags[0] + _separator + (result + 1);
                        Debug.LogWarning($"Updated folder name!");
                    }
                }
                else
                {
                    targetCaptureFolderName += "-1";
                    Debug.LogWarning("Updated folder name!");
                }
            }*/

            var targetCaptureFolderName = $"{DateTime.Now.ToString("yyyy-MM-dd_hh-mm-ss")}";
            _pathToCaptureDir = Application.dataPath.Replace("Assets", string.Empty) + "Recordings/" + targetCaptureFolderName;
            Directory.CreateDirectory(_pathToCaptureDir);
        }

        [ContextMenu("Start Recording")]
        public void StartRecording()
        {
            if (isRecording)
            {
                Debug.LogError($"Already recording! Please wait until it finishes.");
                return;
            }
            
            Setup(); // Set everything up again just in case

            isRecording = true;
            if (Application.isPlaying)
            {
                StartCoroutine(RecordFrames());
            }
            else
            {
                #if UNITY_EDITOR
                EditorCoroutineUtility.StartCoroutineOwnerless(RecordFrames());
                #endif
            }
        }
        
        IEnumerator RecordFrames()
        {
            isRecording = true;
            
            Debug.Log($"Starting to record {maxIterations} frames to {_pathToCaptureDir}!");

            // Create textures required for the capture and assign them to camera
            var rt = new RenderTexture(1024, 1024, 24);
            rt.useMipMap = false;
            rt.autoGenerateMips = false;
            rt.Create();
            
            var currentFrame = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
            captureCamera.targetTexture = rt;

            // Reset time
            _recordTime = 0;
            bool success = true;
            
            while (isRecording)
            {
                // Display progress in editor
                if (EditorUtility.DisplayCancelableProgressBar(
                        $"Recording HAM",
                        $"Recording HAM data.. ({currentIteration}/{maxIterations} iterations, {targetFrameRate} FPS, {targetLength}s length)",
                        currentIteration / (float)maxIterations))
                {
                    Debug.Log($"Recording was cancelled!");
                    success = false;
                    isRecording = false;
                    break;
                }
                
                
                // Set shader globals (time)
                Shader.SetGlobalFloat(RecordTime, _recordTime);
                Shader.SetGlobalFloat(RecordDeltaTime, _recordTimeDelta);
                Shader.SetGlobalFloat(RecordLength, targetLength);
                Shader.SetGlobalFloat(RecordFPS, targetFrameRate);
            
                //captureCamera.Render();
                yield return new WaitForEndOfFrame(); // ensure camera finished rendering the frame
            
                RenderTexture.active = rt;
                //Graphics.CopyTexture(rt, currentFrame); // TODO: use gpu calls for that ...?
                currentFrame.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
                currentFrame.Apply();
            
                // encode bytes and save as file
                byte[] bytes = currentFrame.EncodeToPNG();
                File.WriteAllBytes(Path.Join(_pathToCaptureDir, $"img{currentIteration}.png"), bytes);

                _recordTime = currentIteration / (float)maxIterations;
                _recordTimeDelta = Time.deltaTime;
                
                if (currentIteration > maxIterations || !isRecording)
                {
                    isRecording = false;
                }
                else
                {
                    currentIteration++;
                }
            }

            captureCamera.targetTexture = null;
            RenderTexture.active = null;
            rt.Release();
            DestroyImmediate(currentFrame);
            
            EditorUtility.ClearProgressBar();

            if (success)
            {
                yield return SaveVideo(targetFrameRate, _pathToCaptureDir);
            }
        }

        private static IEnumerator SaveVideo(float framerate, string pathToDirectory)
        {
            //Debug.Log($"Saving video with your FFmpeg installation..");
            // TODO: check if FFmpeg is installed or not.

            var path = pathToDirectory.Replace('\\', '/').Replace("//", "/");
            
            var startInfo = new ProcessStartInfo
            {
                FileName = "ffmpeg",
                Arguments = $"-nostdin " +
                            $"-framerate {framerate} " +
                            $"-start_number 0 " +
                            $"-i \"{path}/img%d.png\" " +
                            $"-c:v libx264 " +
                            $"-pix_fmt yuv420p " +
                            $"\"{path}/output.mp4\"",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                RedirectStandardInput = true
            };

            using (var process = Process.Start(startInfo))
            {
                if (process == null)
                {
                    Debug.LogError($"Failed to start FFmpeg process. Process return value null.");
                    yield break;
                }
                process.StandardInput.Close();
                var error = new StringBuilder();

                process.ErrorDataReceived += (NdiSender, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data))
                    {
                        error.AppendLine(e.Data);
                    }
                };

                process.OutputDataReceived += (sender, e) =>
                {
                    EditorUtility.DisplayProgressBar(
                        $"FFmpeg video encoding in progress", 
                        $"Waiting for FFmpeg..", 1);
                };
                process.BeginErrorReadLine();
                process.BeginOutputReadLine();

                while (!process.HasExited)
                {
                    yield return null;
                }

                if (process.ExitCode != 0)
                {
                    Debug.LogError($"FFmpeg Error: {error}");
                }
                else
                {
                    Debug.Log($"FFmpeg Success!");
                }
            }
            
            EditorUtility.ClearProgressBar();
        }
    }
}
