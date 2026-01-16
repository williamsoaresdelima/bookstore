export type LivroListItemDto = {
  codL: number;
  titulo: string;
  editora: string;
  edicao: number;
  anoPublicacao: string;
};

export type LivroAutorDto = { codAu: number; nome: string };
export type LivroAssuntoDto = { codAs: number; descricao: string };
export type LivroPrecoDto = { codCanal: number; canalNome: string; preco: number };

export type LivroDto = {
  codL: number;
  titulo: string;
  editora: string;
  edicao: number;
  anoPublicacao: string;
  autores: LivroAutorDto[];
  assuntos: LivroAssuntoDto[];
  precos: LivroPrecoDto[];
};

export type LivroPrecoInput = {
  canalCodCanal: number;
  preco: number;
};

export type UpsertLivroModel = {
  titulo: string;
  editora: string;
  edicao: number;
  anoPublicacao: string;
  autorIds: number[];
  assuntoIds: number[];
  precos: LivroPrecoInput[];
};
