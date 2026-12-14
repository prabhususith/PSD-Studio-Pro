using System.Security;
using System.Text;

namespace PSDStudioPro.Media;

/// <summary>Generates SMPTE/Interop DCI Digital Cinema Package (DCP) CPL, PKL, and ASSETMAP XML manifests.</summary>
public static class DcpAuthoringService
{
    public static (string CplXml, string PklXml, string AssetMapXml) GenerateDcpManifests(
        string contentTitle,
        int durationFrames,
        int fps = 24,
        string videoMxfFile = "j2c_video.mxf",
        string audioMxfFile = "pcm_audio.mxf")
    {
        string cplId = $"urn:uuid:{Guid.NewGuid()}";
        string pklId = $"urn:uuid:{Guid.NewGuid()}";
        string assetMapId = $"urn:uuid:{Guid.NewGuid()}";
        string vidId = $"urn:uuid:{Guid.NewGuid()}";
        string audId = $"urn:uuid:{Guid.NewGuid()}";
        string safeTitle = SecurityElement.Escape(contentTitle) ?? "PSD_Studio_Pro_DCP";
        string now = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss+00:00");

        string cpl = $"""
            <?xml version="1.0" encoding="UTF-8"?>
            <CompositionPlaylist xmlns="http://www.smpte-ra.org/schemas/429-7/2006/CPL">
              <Id>{cplId}</Id>
              <AnnotationText>{safeTitle}</AnnotationText>
              <IssueDate>{now}</IssueDate>
              <Issuer>Prabhu Kannan (PSD Technologies)</Issuer>
              <Creator>PSD Studio Pro 1.0.0</Creator>
              <ContentTitleText>{safeTitle}</ContentTitleText>
              <ContentKind>feature</ContentKind>
              <ReelList>
                <Reel>
                  <Id>urn:uuid:{Guid.NewGuid()}</Id>
                  <AssetList>
                    <MainPicture><Id>{vidId}</Id><EditRate>{fps} 1</EditRate><IntrinsicDuration>{durationFrames}</IntrinsicDuration></MainPicture>
                    <MainSound><Id>{audId}</Id><EditRate>{fps} 1</EditRate><IntrinsicDuration>{durationFrames}</IntrinsicDuration></MainSound>
                  </AssetList>
                </Reel>
              </ReelList>
            </CompositionPlaylist>
            """;

        string pkl = $"""
            <?xml version="1.0" encoding="UTF-8"?>
            <PackingList xmlns="http://www.smpte-ra.org/schemas/429-8/2007/PKL">
              <Id>{pklId}</Id>
              <AnnotationText>{safeTitle} PKL</AnnotationText>
              <IssueDate>{now}</IssueDate>
              <Issuer>Prabhu Kannan (PSD Technologies)</Issuer>
              <Creator>PSD Studio Pro 1.0.0</Creator>
              <AssetList>
                <Asset><Id>{vidId}</Id><Type>application/mxf</Type><OriginalFileName>{videoMxfFile}</OriginalFileName></Asset>
                <Asset><Id>{audId}</Id><Type>application/mxf</Type><OriginalFileName>{audioMxfFile}</OriginalFileName></Asset>
              </AssetList>
            </PackingList>
            """;

        string assetMap = $"""
            <?xml version="1.0" encoding="UTF-8"?>
            <AssetMap xmlns="http://www.smpte-ra.org/schemas/429-9/2007/AM">
              <Id>{assetMapId}</Id>
              <Creator>PSD Studio Pro 1.0.0</Creator>
              <VolumeCount>1</VolumeCount>
              <IssueDate>{now}</IssueDate>
              <Issuer>Prabhu Kannan (PSD Technologies)</Issuer>
              <AssetList>
                <Asset><Id>{vidId}</Id><ChunkList><Chunk><Path>{videoMxfFile}</Path></Chunk></ChunkList></Asset>
                <Asset><Id>{audId}</Id><ChunkList><Chunk><Path>{audioMxfFile}</Path></Chunk></ChunkList></Asset>
              </AssetList>
            </AssetMap>
            """;

        return (cpl, pkl, assetMap);
    }
}
