# Delta de candidato — não aplicado nem validado

Base: `f3af9b9d9bc71fdc4fe7d3053ba52dc7f9bda223`

Candidato: `03a6e5b5dce84ca1a512069c0ca1de7910659a8f`

Delta reconstruído por comparação direta do conteúdo integral dos arquivos em ambos os SHAs. Sequências de linhas de origem e destino verificadas. Aplicar após verificar resultado terminal e preflight, sem perder o checkpoint. Não confundir esta documentação com código integrado.

## src/Lyravoxen.Desktop/MainWindow.NextLyrics.cs

```diff
--- a/src/Lyravoxen.Desktop/MainWindow.NextLyrics.cs
+++ b/src/Lyravoxen.Desktop/MainWindow.NextLyrics.cs
@@ -387,13 +387,13 @@
     {
         var videoId = YouTubeLink.TryGetVideoId(_nextVideoUrl);
         if (videoId is null) return "Não há próxima música preparada.";
-        if (RecordingLyricsHoldStore.Shared.IsHeld(videoId)) return RecordingLyricsHoldStore.ReviewMessage +
-            " Corrija pelo Cadastro de Letras no computador.";
+        if (RecordingLyricsHoldStore.Shared.WasHeld(videoId))
+            return "Esta gravação possui histórico de suspensão. Edite e confira a ficha pelo Cadastro de Letras no computador.";
         if (_nextLyrics is null || _nextLyricsVideoId != videoId)
             return "Ainda verificando a letra. Espere alguns segundos e toque de novo.";
         var preview = _nextLyrics;
-        if (RecordingLyricsHoldStore.Shared.IsHeld(preview.SourceVideoId))
-            return "A ficha de origem está suspensa para conferência; pesquise outra candidata.";
+        if (RecordingLyricsHoldStore.Shared.WasHeld(preview.SourceVideoId))
+            return "A candidata possui origem com histórico de suspensão; pesquise outra candidata.";
         var requiresReview = LyricsPreviewService.RequiresSyncReviewForVideo(preview, videoId);
         if (preview.Availability == LyricsAvailability.Library && !requiresReview)
             return "Esta música já tem letra salva. É só tocar.";
@@ -407,6 +407,11 @@
                 "Revisão de sincronização", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
             return "Revisão cancelada. A ficha original permanece intacta.";
 
+        if (!string.Equals(YouTubeLink.TryGetVideoId(_nextVideoUrl), videoId, StringComparison.Ordinal) ||
+            !ReferenceEquals(_nextLyrics, preview) || RecordingLyricsHoldStore.Shared.WasHeld(videoId) ||
+            RecordingLyricsHoldStore.Shared.WasHeld(preview.SourceVideoId))
+            return "A próxima música ou a conferência da candidata mudou. Verifique novamente.";
+
         var typedTrack = _nextTyped is { } typed && typed.VideoId == videoId ? typed.Track : "";
         var typedArtist = _nextTyped is { } typedBoth && typedBoth.VideoId == videoId ? typedBoth.Artist : "";
         var track = typedTrack.Length > 0 ? typedTrack : preview.FoundTrack;
```

## src/Lyravoxen.Desktop/MainWindow.Requests.cs

```diff
--- a/src/Lyravoxen.Desktop/MainWindow.Requests.cs
+++ b/src/Lyravoxen.Desktop/MainWindow.Requests.cs
@@ -983,6 +983,11 @@
             message = "Este pedido não contém um link de YouTube identificável. Não é possível vincular a letra a um vídeo com segurança.";
             return false;
         }
+        if (RecordingLyricsHoldStore.Shared.WasHeld(videoId))
+        {
+            message = "Esta gravação possui histórico de suspensão. Edite e confira a ficha pelo Cadastro de Letras no computador.";
+            return false;
+        }
         if (_permanentLyrics is null)
         {
             message = "O arquivo permanente de letras ainda não está disponível. Confira a configuração da Biblioteca Offline.";
@@ -1015,6 +1020,13 @@
             return;
         }
 
+        if (RecordingLyricsHoldStore.Shared.WasHeld(candidate.SourceVideoId))
+        {
+            workspace.Status = "A candidata possui origem com histórico de suspensão. Pesquise outra candidata ou confira pelo Cadastro.";
+            RefreshRequestsWindow();
+            return;
+        }
+
         if (!candidate.ArtistMatches &&
             System.Windows.MessageBox.Show(_requestsWindow ?? this,
                 "O intérprete retornado pelo catálogo não corresponde claramente ao intérprete informado no pedido. Deseja usar esta versão mesmo assim?",
@@ -1029,6 +1041,16 @@
                 "Revisão de sincronização", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
             return;
 
+        // Recheck after modal dialogs (which may pump dispatcher events).
+        if (!CanStoreRequestLyrics(request, out var currentId, out message) ||
+            !string.Equals(currentId, videoId, StringComparison.Ordinal) ||
+            RecordingLyricsHoldStore.Shared.WasHeld(candidate.SourceVideoId))
+        {
+            workspace.Status = string.IsNullOrWhiteSpace(message) ? "A identidade ou a conferência da candidata mudou. Pesquise novamente." : message;
+            RefreshRequestsWindow();
+            return;
+        }
+
         var librarySync = LyricsPreviewService.LibraryMatch(videoId, _library);
         if (candidate.Cues.Count >= 2 &&
             (candidate.Availability == LyricsAvailability.Synced || candidateNeedsReview ||
@@ -1124,6 +1146,14 @@
                 "Letra do pedido", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
             return;
 
+        if (!CanStoreRequestLyrics(request, out var currentId, out message) ||
+            !string.Equals(currentId, videoId, StringComparison.Ordinal))
+        {
+            workspace.Status = string.IsNullOrWhiteSpace(message) ? "A identidade do pedido mudou. Confira novamente." : message;
+            RefreshRequestsWindow();
+            return;
+        }
+
         track = string.IsNullOrWhiteSpace(track) ? request.Name.Trim() : track.Trim();
         artist = string.IsNullOrWhiteSpace(artist) ? request.Group.Trim() : artist.Trim();
         workspace.Track = track;
@@ -1264,6 +1294,13 @@
 
     private void CompleteRequestLyricsSync(SongRequest request, RequestLyricsWorkspace workspace, string videoId)
     {
+        if (!CanStoreRequestLyrics(request, out var currentId, out var message) ||
+            !string.Equals(currentId, videoId, StringComparison.Ordinal))
+        {
+            workspace.Status = string.IsNullOrWhiteSpace(message) ? "A identidade do pedido mudou. Confira novamente." : message;
+            RefreshRequestsWindow();
+            return;
+        }
         if (!IsRequestVideoPlaying(videoId))
         {
             workspace.Status = "O vídeo deste pedido não está tocando agora. Nenhuma sincronização foi concluída.";
```

## tests/csharp_lint.py

```diff
--- a/tests/csharp_lint.py
+++ b/tests/csharp_lint.py
@@ -403,6 +403,20 @@
     'new RemoteAiSyncStatusSnapshot("", "", "needs_review", 0, 0, "recording_lyrics_suspended", false)' not in remote_status_source or
     'var effective = CurrentRecordingLyricsHeld' not in remote_status_source):
     problems.append('Letra suspensa: remoto não deve anunciar prontidão')
+request_write_guard = requests_text.split('private bool CanStoreRequestLyrics(', 1)[1].split('private LibraryVideo CreateRequestLyricsArchiveVideo(', 1)[0]
+request_candidate_save = requests_text.split('private void SaveRequestLyricsCandidate(', 1)[1].split('private void SaveRequestPlainLyrics(', 1)[0]
+request_plain_save = requests_text.split('private void SaveRequestPlainLyrics(', 1)[1].split('private static LyricCue CloneRequestCue(', 1)[0]
+request_manual_save = requests_text.split('private void CompleteRequestLyricsSync(', 1)[1]
+next_confirm_save = next_lyrics_text.split('private string ConfirmNextLyrics()', 1)[1].split('private (bool Ok, string Message) PrepareNextForRemote(', 1)[0]
+if ('RecordingLyricsHoldStore.Shared.WasHeld(videoId)' not in request_write_guard or
+    request_candidate_save.count('CanStoreRequestLyrics(') < 2 or
+    request_candidate_save.count('RecordingLyricsHoldStore.Shared.WasHeld(candidate.SourceVideoId)') < 2 or
+    request_plain_save.count('CanStoreRequestLyrics(') < 2 or
+    'CanStoreRequestLyrics(' not in request_manual_save or
+    next_confirm_save.count('RecordingLyricsHoldStore.Shared.WasHeld(videoId)') < 2 or
+    next_confirm_save.count('RecordingLyricsHoldStore.Shared.WasHeld(preview.SourceVideoId)') < 2 or
+    '!ReferenceEquals(_nextLyrics, preview)' not in next_confirm_save):
+    problems.append('Letra suspensa: todas as gravações indiretas e confirmações após diálogo precisam preservar decisão e identidade')
 if 'video.Cues = preview.Cues.Select(LyricsPreviewService.CopyCue).ToList();' not in next_lyrics_text:
     problems.append('Próxima: confirmação deve preservar confiança e identidade dos cues')
 if 'SavedLyricsOptOutActiveForCurrentVideo ? null : _library.SelectMany' not in main_text:
```
