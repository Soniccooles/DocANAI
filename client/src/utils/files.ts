import type { GetFormatResponse } from '../types/api'

export const getFileType = (file: File): string =>
    file.name.split('.').pop()?.toLowerCase() || ''

export const isFileValid = (file: File, formats: GetFormatResponse[]): boolean => {
  const extension = `.${getFileType(file)}`
  const format = formats.find(f => f.extension === extension)

  return !!format && file.size <= format.maxSize
}