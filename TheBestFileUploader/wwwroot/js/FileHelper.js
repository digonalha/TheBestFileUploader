var blobSize = 0;
var totalchunk = 0;

$('document').ready(async () => { await listFiles() });

async function listFiles() {
    $.ajax({
        async: true,
        url: `/File/FileList/`,
        type: 'GET',
    }).done((response) => {
        $('.list-files').html(response);
    });
}

async function upload() {
    const input = $('.inputFile');
    const blob = input[0].files[0];
    const folderUuid = '@(Guid.NewGuid())';

    if (!blob) {
        return;
    }

    blobSize = blob.size;

    updateInfo("Transferindo arquivo...");

    $('.inputFile').attr('disabled', 'disabled');

    await parseFileToSend(folderUuid, blob).catch(e => { clearInputFile(); updateInfo(`Ocorreu um erro durante a transferência. Tente novamente mais tarde.`) });
    //ao finalizar o envio dos arquivos:
    await uploadComplete(folderUuid, blob.name).catch(e => { clearInputFile(); updateInfo(`Não foi possivel processar o arquivo enviado. Tente novamente mais tarde.`) });
}

async function parseFileToSend(folderUuid, blob) {
    const fileNameWithExt = blob.name;
    const maxChunkSizeInMB = 25 //MB
    const chunkInBytes = 1024 ** 2 * maxChunkSizeInMB;

    let start = 0;
    let end = chunkInBytes;
    let order = 0;
    totalchunk = 0;

    while (start < blob.size) {
        const chunk = blob.slice(start, end);
        start = end;
        end = start + chunkInBytes;

        await uploadFileChunk(chunk, folderUuid, fileNameWithExt, order);

        order++;
    }

    updateInfo("Falta pouco...");
}

async function uploadFileChunk(chunk, folderUuid, fileName, order) {
    const formData = new FormData();

    formData.append("chunk", chunk);
    formData.append("folderUuid", folderUuid);
    formData.append("fileName", fileName);
    formData.append("order", order);

    await $.ajax({
        async: true,
        type: "POST",
        url: "/File/Upload",
        data: formData,
        processData: false,
        contentType: false,
    }).done(() => {
        totalchunk += chunk.size;
        updateProgressBar(parseInt((totalchunk / blobSize) * 100));
    });
}

async function uploadComplete(folderUuid, fileName) {

    let formData = new FormData();

    formData.append('folderUuid', folderUuid);
    formData.append('fileName', fileName);

    await $.ajax({
        async: true,
        type: "POST",
        url: "/File/UploadComplete",
        data: formData,
        processData: false,
        contentType: false,
    }).done(async () => {
        clearInputFile();
        updateInfo(`Transferência do arquivo "${fileName}" finalizada!`);
        await listFiles();
    });
}

async function downloadFile(ide, name) {
    await toggleActionButtons(ide, 'download', false);

    data = { fileName: name };

    //download só é possível ser feito utilizando xhr direto, ajax da erro.
    //trabalhar em cima desse código aq, aparentemente ta funcionando tudo ok!

    var xhr = new XMLHttpRequest();
    xhr.open("GET", `File/Download?fileName=${name}`, true);
    xhr.responseType = "blob";

    //ao finalizar o request, caso haja sucesso, vai iniciar o download do arquivo.
    xhr.onload = async function (e) {
        if (this.status == 200) {
            var blob = this.response;

            var filename = "";
            var disposition = xhr.getResponseHeader('Content-Disposition');
            if (disposition && disposition.indexOf('attachment') !== -1) {
                var filenameRegex = /filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/;
                var matches = filenameRegex.exec(disposition);
                if (matches != null && matches[1]) filename = matches[1].replace(/['"]/g, '');
            }

            var a = document.createElement('a');
            a.href = window.URL.createObjectURL(blob);
            a.download = filename;
            a.dispatchEvent(new MouseEvent('click'));

            await toggleActionButtons(ide, 'download', true);
        }
    }

    xhr.send(data);
}

async function deleteFile(ide, name) {
    await toggleActionButtons(ide, "trash", false);

    const formData = new FormData();
    formData.append("fileName", name);

    await $.ajax({
        async: true,
        type: "DELETE",
        url: "/File/Delete",
        data: formData,
        processData: false,
        contentType: false,
    }).done(async () => {
        await listFiles();
    });
}

function updateInfo(msg) {
    $(".info").css({ "visibility": msg ? "visible" : "hidden" });
    $('.info').text(msg);
}

function updateProgressBar(perc) {
    $('.progress-bar').css({ "width": perc + '%' }).attr('aria-valuenow', perc);
    $('.lbl-progbar').text(`${parseInt(totalchunk / 1024 ** 2)} / ${parseInt(blobSize / 1024 ** 2)} MB - ${perc}%`);
}

function clearInputFile() {
    $('.inputFile').removeAttr('disabled');
    $('.inputFile').val('');
}

async function toggleActionButtons(ide, iconName, enable) {
    $(`#btn-download-${ide}`).prop('disabled', !enable);
    $(`#btn-trash-${ide}`).prop('disabled', !enable);

    $(`#i${iconName}-${ide}`).attr('class', enable ? `fas fa-${iconName}` : 'fas fa-circle-notch fa-spin');
}

function playFile(fileUuid, fileName, contentType) {
    $('.vp').html('');

    $(`.videoPlayer-${fileUuid}`).html(`
            <video width="350" controls="controls">
                <source src="File/Stream?fileName=${fileName}" type="${contentType}" />
                Não foi possível carregar o video. Verifique se o seu browser tem suporte.
            </video>`);
}

