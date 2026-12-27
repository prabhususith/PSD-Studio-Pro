using PSDStudioPro.Animation;
using PSDStudioPro.Audio;
using PSDStudioPro.Core.Contracts;
using PSDStudioPro.Core.Experience;
using PSDStudioPro.Core.Portable;
using PSDStudioPro.Core.Project;
using PSDStudioPro.Core.Themes;
using PSDStudioPro.ImageStudio;
using PSDStudioPro.Media;
using PSDStudioPro.Timeline;
using PSDStudioPro.VfxAi;
using Xunit;

namespace PSDStudioPro.Tests;

public class CoreAndEngineTests
{
    [Fact]
    public void PortableMode_DetectsDoLocalConfAndFlag()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "psd_portable_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        try
        {
            var standard = new PortablePathResolver(tempDir, Array.Empty<string>(), tempDir);
            Assert.False(standard.IsPortable);

            var flagMode = new PortablePathResolver(tempDir, new[] { "--portable" }, tempDir);
            Assert.True(flagMode.IsPortable);
            Assert.Equal(Path.Combine(tempDir, "config"), flagMode.ConfigRoot);

            File.WriteAllText(Path.Combine(tempDir, PortablePathResolver.LocalConfFileName), "<localConf/>");
            var xmlMode = new PortablePathResolver(tempDir, Array.Empty<string>(), tempDir);
            Assert.True(xmlMode.IsPortable);
            xmlMode.EnsureDirectoriesCreated();
            Assert.True(Directory.Exists(xmlMode.ThemesDirectory));
        }
        finally
        {
            Directory.Delete(tempDir, recursive: true);
        }
    }

    [Fact]
    public void ExperienceModes_SwitchAndGateFeaturesProperly()
    {
        var svc = new ExperienceModeService();
        Assert.Equal(ExperienceMode.Recommended, svc.CurrentMode);
        Assert.False(svc.IsFeatureEnabled(StudioFeature.NodeVfxGraph));

        svc.SetMode(ExperienceMode.Basic);
        Assert.True(svc.IsFeatureEnabled(StudioFeature.TrimAndSplit));
        Assert.False(svc.IsFeatureEnabled(StudioFeature.MultiTrackTimeline));

        svc.SetMode(ExperienceMode.Moderate);
        Assert.True(svc.IsFeatureEnabled(StudioFeature.AutoCaptions));
        Assert.False(svc.IsFeatureEnabled(StudioFeature.SpatialAudioMixer));

        svc.SetMode(ExperienceMode.Advanced);
        Assert.True(svc.IsFeatureEnabled(StudioFeature.NodeVfxGraph));
        Assert.True(svc.IsFeatureEnabled(StudioFeature.Imax12ChAndAdmBwf));
    }

    [Fact]
    public void ProjectDocument_ResolvesImaxAndSocialAspectDimensions()
    {
        Assert.Equal((3840, 2686), PsdProjectDocument.ResolveDimensions(AspectRatioMode.Imax143, 3840));
        Assert.Equal((3840, 2022), PsdProjectDocument.ResolveDimensions(AspectRatioMode.Imax190, 3840));
        Assert.Equal((2160, 3840), PsdProjectDocument.ResolveDimensions(AspectRatioMode.Vertical916, 3840));
        Assert.Equal((3840, 2160), PsdProjectDocument.ResolveDimensions(AspectRatioMode.Landscape169, 3840));
    }

    [Fact]
    public void MediaEngine_ComputesPrecisionSeekbarCorrectly()
    {
        var engine = new MediaEngine();
        Assert.Equal(60.0, engine.ComputeSeekPositionSeconds(500, 1000, 120), 3);
        Assert.Equal(0.0, engine.ComputeSeekPositionSeconds(-10, 1000, 120), 3);
        Assert.Equal(120.0, engine.ComputeSeekPositionSeconds(1500, 1000, 120), 3);
    }

    [Fact]
    public void TimelineEngine_RippleDeleteAndWordCaptionsWork()
    {
        var tl = new TimelineEngine();
        TimelineTrack track = tl.AddTrack("V1", TimelineTrackKind.Video);
        TimelineClip c1 = tl.AddClip(track.Id, "a.mp4", 0, 10);
        TimelineClip c2 = tl.AddClip(track.Id, "b.mp4", 10, 5);

        Assert.True(tl.RippleDeleteClip(track.Id, c1.Id));
        Assert.Single(track.Clips);
        Assert.Equal(0.0, track.Clips[0].StartSeconds, 3);

        var captions = tl.GenerateWordCaptions("IMAX Mastering Suite", 1.0, 2.0);
        Assert.Equal(3, captions.Count);
        Assert.Equal("IMAX", captions[0].Word);
    }

    [Fact]
    public void AnimationAndMoCap_SolveIkAndParseBvh()
    {
        var anim = new AnimationEngine();
        var joints = anim.SolveTwoBoneIk(0, 0, 10, 10, 14, 0);
        Assert.Equal(3, joints.Count);
        Assert.Equal(3, anim.MapTextToLipSyncPhonemes("PSD").Count);

        var mocap = new MoCapEngine();
        string bvh = """
            HIERARCHY
            ROOT Hips
            {
              OFFSET 0 0 0
              CHANNELS 6 Xposition Yposition Zposition Zrotation Xrotation Yrotation
            }
            MOTION
            Frames: 1
            Frame Time: 0.033333
            1.0 2.0 3.0 10.0 20.0 30.0
            """;
        var frames = mocap.ParseBvh(bvh);
        Assert.Single(frames);
        Assert.Equal(1.0, frames[0].Joints[0].X, 3);
    }

    [Fact]
    public void NodeCompositor_PreventsCyclesAndParsesCubeLut()
    {
        var comp = new NodeCompositor();
        Assert.True(comp.AddNode(new CompositorNode("n1", "Input", new())));
        Assert.True(comp.AddNode(new CompositorNode("n2", "Grade", new())));
        Assert.True(comp.Connect("n1", "n2"));
        Assert.False(comp.Connect("n2", "n1"));
        Assert.Equal(new[] { "n1", "n2" }, comp.GetTopologicalOrder());

        string cube = "LUT_3D_SIZE 2\n" + string.Join("\n", Enumerable.Repeat("0.5 0.5 0.5", 8));
        Assert.True(comp.TryParseCubeLut(cube, out int size, out float[] data));
        Assert.Equal(2, size);
        Assert.Equal(24, data.Length);
    }

    [Fact]
    public void SpatialAudioAndDubbing_GenerateAdmBwfAndCountdown()
    {
        var spatial = new SpatialRenderer();
        spatial.UpsertObject(new SpatialObject3D("o1", "Jet", 1, 0, 0, 45, 15, 0.1f));
        string xml = spatial.GenerateAdmBwfXml("Test", SpatialBusLayout.Atmos714, spatial.Objects);
        Assert.Contains("ITU-R_BS.2076-2", xml);

        string wavPath = Path.Combine(Path.GetTempPath(), $"adm_{Guid.NewGuid():N}.wav");
        try
        {
            spatial.WriteAdmBwfWav(wavPath, new float[4800 * 12], 12, 48000, xml);
            Assert.True(File.Exists(wavPath));
            Assert.True(new FileInfo(wavPath).Length > 1024);
        }
        finally
        {
            if (File.Exists(wavPath)) File.Delete(wavPath);
        }

        var dub = new DubbingEngine();
        Assert.Equal(new[] { 3, 2, 1 }, dub.GetPunchInCountdown(3));
    }

    [Fact]
    public void ImageCanvas_CompositesMultipleLayers()
    {
        var canvas = new ImageCanvas(2, 2);
        ImageLayer bg = canvas.AddLayer("BG", ImageBlendMode.Normal, 1f);
        Array.Fill(bg.RgbaPixels, (byte)255);
        byte[] output = new byte[2 * 2 * 4];
        canvas.CompositeToRgba(output);
        Assert.Equal(255, output[0]);
        Assert.Equal(255, output[3]);
    }

    [Fact]
    public void StudioPreferences_SavesAndLoadsInPortableDirectory()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "psd_prefs_" + Guid.NewGuid().ToString("N"));
        try
        {
            var prefs = new StudioPreferences
            {
                DefaultExperienceMode = ExperienceMode.Advanced,
                PreferredEncoder = HardwareEncoderBackend.Nvenc,
                AudioSampleRate = 192000
            };
            prefs.Save(tempDir);

            StudioPreferences loaded = StudioPreferences.Load(tempDir);
            Assert.Equal(ExperienceMode.Advanced, loaded.DefaultExperienceMode);
            Assert.Equal(HardwareEncoderBackend.Nvenc, loaded.PreferredEncoder);
            Assert.Equal(192000, loaded.AudioSampleRate);
        }
        finally
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, recursive: true);
        }
    }

    [Fact]
    public void SpectralAnalyzerAnd31BandBiquadEq_ProcessAudioCorrectly()
    {
        float[] samples = new float[1024];
        for (int i = 0; i < samples.Length; i++)
            samples[i] = 0.5f * MathF.Sin(2f * MathF.PI * 1000f * i / 48000f);

        float[] spectrum = SpectralAnalyzer.ComputeMagnitudeSpectrumDb(samples, 512);
        Assert.Equal(256, spectrum.Length);

        var dsp = new AudioDspGraph(48000);
        float[] gains = new float[31];
        gains[17] = 6.0f; // +6 dB at 1 kHz
        dsp.Apply31BandEq(samples, 48000, gains);
        Assert.InRange(samples[100], -1.0f, 1.0f);
    }

    [Fact]
    public void SoftwareFrameProcessor_AppliesGradeAndComputesScopes()
    {
        byte[] rgba = new byte[16 * 16 * 4];
        Array.Fill(rgba, (byte)128);
        SoftwareFrameProcessor.ApplyGradeAndLut(rgba, 0.05f, 1.1f, 1.1f);
        var scopes = SoftwareFrameProcessor.ComputeScopes(rgba, 32);
        Assert.Equal(32, scopes.LumaHistogram.Length);
        Assert.Equal(256, scopes.LumaHistogram.Sum());
    }

    [Fact]
    public void ThemeRegistry_HasAtLeast120BuiltInHighContrastThemes()
    {
        var reg = new ThemeRegistry();
        Assert.True(reg.Themes.Count >= 120);
        Assert.All(reg.Themes, t => Assert.False(string.IsNullOrWhiteSpace(t.TextPrimaryHex)));
    }

    [Fact]
    public void SubtitleDcpAndSceneMixer_GenerateValidOutputs()
    {
        string srt = SubtitleService.ExportSrt(new[] { new SubtitleCue(1, 0, 1.5, "Hello IMAX") });
        string ass = SubtitleService.ExportAss(new[] { new SubtitleCue(1, 0, 1.5, "Hello IMAX") });
        Assert.Contains("00:00:00,000 --> 00:00:01,500", srt);
        Assert.Contains("[V4+ Styles]", ass);

        var (cpl, pkl, assetMap) = DcpAuthoringService.GenerateDcpManifests("Feature", 2400, 24);
        Assert.Contains("CompositionPlaylist", cpl);
        Assert.Contains("PackingList", pkl);
        Assert.Contains("AssetMap", assetMap);

        string obsArgs = SceneMixerService.BuildMultiSourceSceneArgs("out.mp4", 60, true);
        Assert.Contains("overlay=W-w-24:H-h-24", obsArgs);

        var img = new ImageCanvas(16, 16);
        img.AddVectorRectLayer("Box", 0, 0, 8, 8, 255, 200, 0);
        Assert.Contains("<svg", img.ExportSvgDocument());
    }

    [Fact]
    public void DownloaderService_BuildsAdvancedArgsAndParsesProgress()
    {
        var dl = new DownloaderService();
        var req = new DownloadRequest(
            Url: "https://www.youtube.com/watch?v=test",
            OutputDirectory: "C:\\temp",
            CookiesFromBrowser: "chrome",
            RemoveSponsorBlock: true,
            PlaylistItems: "1-5",
            UseAria2c: true);
        string args = dl.BuildYtDlpArguments(req);
        Assert.Contains("--cookies-from-browser chrome", args);
        Assert.Contains("--sponsorblock-remove all", args);
        Assert.Contains("--playlist-items \"1-5\"", args);
        Assert.Contains("--downloader aria2c", args);

        Assert.True(DownloaderService.TryParseProgress("[download]  45.2% of  120.50MiB at  8.40MiB/s ETA 00:08", out var info));
        Assert.NotNull(info);
        Assert.Equal(45.2, info!.Percent, 1);
        Assert.Equal("8.40MiB/s", info.Speed);
        Assert.Equal("00:08", info.Eta);

        var resReq = new DownloadRequest(
            Url: "https://www.youtube.com/watch?v=test",
            OutputDirectory: "C:\\out",
            MaxHeight: 8640,
            TargetFps: 120,
            AudioBitrateKbps: 320,
            OutputContainer: "mkv");
        string resArgs = dl.BuildYtDlpArguments(resReq);
        Assert.Contains("vcodec^=avc1", resArgs);
        Assert.Contains("acodec^=mp4a", resArgs);
        Assert.Contains("[height<=8640][fps<=120]", resArgs);
        Assert.Contains("--merge-output-format mkv", resArgs);
        Assert.DoesNotContain("--write-auto-subs", resArgs);

        var audReq = new DownloadRequest(
            Url: "https://www.youtube.com/watch?v=test",
            OutputDirectory: "C:\\out",
            AudioOnly: true,
            AudioFormat: "mp3",
            AudioBitrateKbps: 32);
        string audArgs = dl.BuildYtDlpArguments(audReq);
        Assert.Contains("--audio-format mp3", audArgs);
        Assert.Contains("--audio-quality 32K", audArgs);
        Assert.Contains("--no-playlist", audArgs);

        var winSys = ThemeRegistry.CreateWindowsSystemTheme(forceLight: true);
        Assert.Equal("psd-windows-default", winSys.Id);
        Assert.False(winSys.IsDark);

        var imgFx = new ImageConverterAndEffectsService();
        byte[] px = new byte[4 * 4 * 4];
        Array.Fill(px, (byte)120);
        byte[] up = imgFx.Upscale(px, 4, 4, 2);
        Assert.Equal(8 * 8 * 4, up.Length);
        imgFx.ApplyEffect(up, 8, 8, ImageEffectPreset.Sepia);
        byte[] rot = imgFx.Rotate90Clockwise(px, 4, 4);
        Assert.Equal(px.Length, rot.Length);
        Assert.Contains(".webp", ImageConverterAndEffectsService.SupportedExtensions);

        var f2050 = new FutureMedia2050Service();
        string c2pa = f2050.SignC2paProvenanceManifest("sample.mp4", "Prabhu Kannan", "PSD Technologies");
        Assert.Contains("sha256", c2pa);
        Assert.Contains("Prabhu Kannan", c2pa);
        Assert.Contains("master.m3u8", f2050.GenerateAdaptiveStreamingLadderArgs("in.mp4", "out"));
        Assert.Contains("hstack", f2050.BuildStereoscopicXr180Args("l.mp4", "r.mp4", "xr.mp4"));
        Assert.Contains("format ascii 1.0", f2050.Generate3DGaussianSplatMetadata("Scene", 100));
        Assert.Equal("SetAspectRatio", f2050.ParseNaturalLanguageCommand("imax 1.90").Action);
        Assert.Equal("SetTheme", f2050.ParseNaturalLanguageCommand("windows theme").Action);

        string tmpFile = Path.GetTempFileName();
        try
        {
            File.WriteAllText(tmpFile, "PSD Studio Pro Integrity Test");
            Assert.Equal(64, MediaEngine.ComputeFileSha256(tmpFile).Length);
            var recent = new RecentProjectsService(Path.GetDirectoryName(tmpFile)!);
            recent.Add(tmpFile);
            Assert.Contains(tmpFile, recent.Items);
        }
        finally { if (File.Exists(tmpFile)) File.Delete(tmpFile); }

        var dsp = new AudioDspGraph(48000);
        float[] echoBuf = new float[24000];
        echoBuf[0] = 0.8f;
        dsp.ApplyEcho(echoBuf, 48000, 0.1, 0.5f);
        Assert.True(echoBuf[4800] > 0.3f);

        Assert.Contains("overlay=W-w-24:H-h-24", MediaEngine.BuildPipOverlayArgs("a.mp4", "b.mp4", "out.mp4"));

        byte[] frameBuf = new byte[160 * 90 * 4];
        Array.Fill(frameBuf, (byte)200);
        imgFx.AddCinemaLetterboxFrame(frameBuf, 160, 90, 2.39f);
        Assert.Equal(0, frameBuf[0]); // Top bar pixel is black
        Assert.Equal(255, frameBuf[3]); // Alpha opaque
    }
}
