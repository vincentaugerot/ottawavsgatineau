import { flow as craCfbc } from '../flows/cra-cfbc.ts';
import { flow as craPdoc } from '../flows/cra-pdoc.ts';
import { flow as financesQuebecRevenuDisponible } from '../flows/finances-quebec-revenu-disponible.ts';
import { flow as taxtipsOntario } from '../flows/taxtips-ontario.ts';
import { CaptureError } from './errors.ts';
import type { Flow } from './flow.ts';

/** The flows of `tools/capture/flows/`, by the name `--flow` takes. */
export const FLOWS: readonly Flow[] = [craCfbc, craPdoc, financesQuebecRevenuDisponible, taxtipsOntario];

export function flowNamed(name: string): Flow {
  const flow = FLOWS.find((candidate) => candidate.name === name);
  if (flow === undefined) {
    throw new CaptureError('invalid-argument', `Unknown flow "${name}": expected one of ${FLOWS.map((candidate) => candidate.name).join(', ')}.`);
  }
  return flow;
}
