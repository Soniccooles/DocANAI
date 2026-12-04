import { computed, type Ref } from 'vue'
import type { GetFormatResponse } from '../types/api'
import { isFileValid } from '../utils/files'

export const useFileFormats = (formats: Ref<GetFormatResponse[]>) => {
    const accept = computed(() =>
        formats.value
            .map(f => f.extension)
            .join(','))

    const formatsLabel = computed(() =>
        formats.value
            .map(f => f.extension.slice(1).toUpperCase())
            .join(', '))

    const isValid = (file: File) => isFileValid(file, formats.value)

    return { accept, formatsLabel, isValid }
}