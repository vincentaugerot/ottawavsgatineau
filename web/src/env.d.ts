interface ImportMetaEnv {
  /** The public address of the API, called from the browser (src/api/address.ts). */
  readonly PUBLIC_API_URL?: string;
}

interface ImportMeta {
  readonly env: ImportMetaEnv;
}
