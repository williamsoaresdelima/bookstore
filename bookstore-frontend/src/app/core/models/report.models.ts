export type BookReportSubjectDto = {
  assuntoId: number;
  assuntoDescricao: string;
};

export type BookReportBookDto = {
  livroId: number;
  livroTitulo: string;
  livroEditora: string;
  livroEdicao: number;
  livroAnoPublicacao: string;
  assuntos: BookReportSubjectDto[];
};

export type BookReportAuthorDto = {
  autorId: number;
  autorNome: string;
  livros: BookReportBookDto[];
};
