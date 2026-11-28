const escapeHtml = (value) =>
  String(value ?? '')
    .replace(/&/g, '&amp;')
    .replace(/</g, '&lt;')
    .replace(/>/g, '&gt;')
    .replace(/"/g, '&quot;')
    .replace(/'/g, '&#39;');

const PRINT_STYLES = `
  @page { size: A4; margin: 18mm; }
  body {
    font-family: 'Segoe UI', -apple-system, BlinkMacSystemFont, sans-serif;
    color: #0f172a;
    line-height: 1.55;
    font-size: 13px;
    margin: 0;
  }
  .header {
    border-bottom: 2px solid #4f46e5;
    padding-bottom: 12px;
    margin-bottom: 18px;
  }
  .brand {
    font-size: 11px;
    font-weight: 700;
    letter-spacing: 0.08em;
    text-transform: uppercase;
    color: #4f46e5;
  }
  h1 { font-size: 20px; margin: 6px 0 8px; color: #0f172a; }
  .meta { color: #475569; font-size: 12px; }
  .section { margin-bottom: 16px; page-break-inside: avoid; }
  h2 {
    font-size: 15px;
    color: #1e293b;
    border-left: 3px solid #4f46e5;
    padding-left: 8px;
    margin: 0 0 8px;
  }
  h3 { font-size: 13px; color: #334155; margin: 8px 0 4px; }
  p { margin: 0 0 8px; }
  ul, ol { margin: 4px 0 10px 20px; padding: 0; }
  li { margin-bottom: 4px; }
  .box {
    background: #f8fafc;
    border: 1px solid #e2e8f0;
    border-radius: 8px;
    padding: 10px 14px;
    margin-bottom: 12px;
  }
  .footer {
    margin-top: 24px;
    border-top: 1px solid #cbd5e1;
    padding-top: 8px;
    font-size: 11px;
    color: #64748b;
    text-align: right;
  }
`;

const openPrintWindow = (documentTitle, bodyHtml) => {
  const printWindow = window.open('', '_blank', 'width=900,height=700');
  if (!printWindow) {
    return false;
  }

  printWindow.document.open();
  printWindow.document.write(`<!doctype html>
    <html lang="tr">
      <head>
        <meta charset="utf-8" />
        <title>${escapeHtml(documentTitle)}</title>
        <style>${PRINT_STYLES}</style>
      </head>
      <body>
        ${bodyHtml}
        <div class="footer">PedagoAI &bull; ${escapeHtml(new Date().toLocaleDateString('tr-TR'))}</div>
      </body>
    </html>`);
  printWindow.document.close();
  printWindow.focus();
  setTimeout(() => {
    printWindow.print();
  }, 250);
  return true;
};

export const MATERIAL_TYPE_LABELS = {
  Worksheet: 'Çalışma Kağıdı',
  Summary: 'Konu Özeti',
  PresentationOutline: 'Sunum Taslağı',
  StudyGuide: 'Çalışma Rehberi',
};

export const MODEL_LABELS = {
  FiveE: '5E Öğretim Modeli',
  DirectInstruction: 'Doğrudan Öğretim',
  InquiryBased: 'Sorgulama Temelli Öğrenme',
  ProjectBasedLearning: 'Proje Tabanlı Öğrenme (PBL)',
  CooperativeLearning: 'İşbirlikli Öğrenme',
};

export const printMaterialDocument = (material) => {
  const content = material.content || {};
  const sectionsHtml = (content.sections || [])
    .map(
      (sec) => `
      <div class="section">
        <h2>${escapeHtml(sec.heading)}</h2>
        <p>${escapeHtml(sec.body).replace(/\n/g, '<br/>')}</p>
        ${
          sec.discussionPrompts?.length
            ? `<h3>Tartışma Soruları</h3><ul>${sec.discussionPrompts
                .map((q) => `<li>${escapeHtml(q)}</li>`)
                .join('')}</ul>`
            : ''
        }
      </div>`
    )
    .join('');

  const takeawaysHtml = content.keyTakeaways?.length
    ? `<div class="section box"><h2>Temel Çıkarımlar</h2><ul>${content.keyTakeaways
        .map((t) => `<li>${escapeHtml(t)}</li>`)
        .join('')}</ul></div>`
    : '';

  const practiceHtml = content.practiceQuestions?.length
    ? `<div class="section"><h2>Alıştırma Soruları</h2><ol>${content.practiceQuestions
        .map((q) => `<li>${escapeHtml(q)}</li>`)
        .join('')}</ol></div>`
    : '';

  const html = `
    <div class="header">
      <div class="brand">PedagoAI &bull; ${escapeHtml(MATERIAL_TYPE_LABELS[material.materialType] || material.materialType)}</div>
      <h1>${escapeHtml(material.title)}</h1>
      <div class="meta">${escapeHtml(material.subject)} &bull; ${escapeHtml(material.gradeLevel)} &bull; Konu: ${escapeHtml(material.topic)}</div>
    </div>
    ${content.overview ? `<div class="box"><p>${escapeHtml(content.overview)}</p></div>` : ''}
    ${sectionsHtml}
    ${takeawaysHtml}
    ${practiceHtml}
  `;

  return openPrintWindow(material.title, html);
};

export const printLessonPlanDocument = (plan) => {
  const content = plan.content || {};
  const outcomesHtml = plan.learningOutcomes?.length
    ? `<div class="section box"><h2>Öğrenme Kazanımları</h2><ul>${plan.learningOutcomes
        .map((o) => `<li>${escapeHtml(o)}</li>`)
        .join('')}</ul></div>`
    : '';

  const phasesHtml = (content.phases || [])
    .map(
      (phase) => `
      <div class="section box">
        <h2>${escapeHtml(phase.phaseName)} (${escapeHtml(phase.durationMinutes)} dk)</h2>
        ${
          phase.teacherActions?.length
            ? `<h3>Öğretmen Uygulamaları</h3><ul>${phase.teacherActions
                .map((a) => `<li>${escapeHtml(a)}</li>`)
                .join('')}</ul>`
            : ''
        }
        ${
          phase.studentActions?.length
            ? `<h3>Öğrenci Etkinlikleri</h3><ul>${phase.studentActions
                .map((a) => `<li>${escapeHtml(a)}</li>`)
                .join('')}</ul>`
            : ''
        }
        ${
          phase.materialsNeeded?.length
            ? `<p><strong>Gerekli Materyaller:</strong> ${escapeHtml(phase.materialsNeeded.join(', '))}</p>`
            : ''
        }
      </div>`
    )
    .join('');

  const html = `
    <div class="header">
      <div class="brand">PedagoAI &bull; ${escapeHtml(MODEL_LABELS[plan.instructionalModel] || plan.instructionalModel)}</div>
      <h1>${escapeHtml(plan.title)}</h1>
      <div class="meta">${escapeHtml(plan.subject)} &bull; ${escapeHtml(plan.gradeLevel)} &bull; Süre: ${escapeHtml(plan.durationMinutes)} dakika</div>
    </div>
    ${content.summary ? `<p>${escapeHtml(content.summary)}</p>` : ''}
    ${outcomesHtml}
    ${phasesHtml}
    ${
      content.assessmentStrategy
        ? `<div class="section"><h2>Ölçme ve Değerlendirme</h2><p>${escapeHtml(content.assessmentStrategy)}</p></div>`
        : ''
    }
    ${
      content.differentiationNotes
        ? `<div class="section"><h2>Farklılaştırma Notları</h2><p>${escapeHtml(content.differentiationNotes)}</p></div>`
        : ''
    }
  `;

  return openPrintWindow(plan.title, html);
};
