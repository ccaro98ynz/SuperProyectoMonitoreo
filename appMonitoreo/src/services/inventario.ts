import { apiRequest } from './apiRequest';
import type { Existencia } from '../types/inventarioDtos';

export const fetchExistencias = () =>
    apiRequest<Existencia[]>('/inventory/existencias');