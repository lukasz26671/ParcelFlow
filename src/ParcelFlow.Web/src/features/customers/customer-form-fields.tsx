import { useFormContext } from 'react-hook-form'
import { FormField } from '@/components/FormField'
import { FormSection } from '@/components/FormSection'
import { Input } from '@/components/ui/input'
import type { CustomerFormValues } from '@/features/customers/customer-form-values'

export function CustomerFormFields({ idPrefix, withCode }: { idPrefix: string; withCode?: boolean }) {
  const {
    register,
    formState: { errors },
  } = useFormContext<CustomerFormValues>()
  const id = (name: string) => `${idPrefix}-${name}`

  return (
    <div className="divide-border divide-y">
      <FormSection title="Firma">
        <div className="grid gap-3 sm:grid-cols-3">
          <FormField
            id={id('name')}
            label="Nazwa"
            error={errors.name?.message}
            className={withCode ? 'sm:col-span-2' : 'sm:col-span-3'}
          >
            <Input id={id('name')} maxLength={200} {...register('name')} />
          </FormField>
          {withCode ? (
            <FormField id={id('code')} label="Kod" error={errors.code?.message}>
              <Input id={id('code')} maxLength={32} {...register('code')} />
            </FormField>
          ) : null}
        </div>
        <div className="grid gap-3 sm:grid-cols-2">
          <FormField id={id('nip')} label="NIP" error={errors.nip?.message}>
            <Input id={id('nip')} maxLength={18} inputMode="numeric" {...register('nip')} />
          </FormField>
          <FormField
            id={id('contact-person')}
            label="Osoba kontaktowa"
            error={errors.contactPerson?.message}
          >
            <Input id={id('contact-person')} maxLength={200} {...register('contactPerson')} />
          </FormField>
        </div>
      </FormSection>
      <FormSection title="Kontakt">
        <div className="grid gap-3 sm:grid-cols-2">
          <FormField id={id('email')} label="E-mail" error={errors.email?.message}>
            <Input id={id('email')} type="email" autoComplete="email" {...register('email')} />
          </FormField>
          <FormField id={id('phone')} label="Telefon" error={errors.phone?.message}>
            <Input id={id('phone')} type="tel" autoComplete="tel" {...register('phone')} />
          </FormField>
        </div>
      </FormSection>
      <FormSection title="Adres">
        <FormField id={id('address')} label="Ulica i numer" error={errors.addressLine1?.message}>
          <Input id={id('address')} {...register('addressLine1')} />
        </FormField>
        <div className="grid gap-3 sm:grid-cols-[8rem_minmax(0,1fr)_5rem]">
          <FormField id={id('postal')} label="Kod pocztowy" error={errors.postalCode?.message}>
            <Input id={id('postal')} {...register('postalCode')} />
          </FormField>
          <FormField id={id('city')} label="Miasto" error={errors.city?.message}>
            <Input id={id('city')} {...register('city')} />
          </FormField>
          <FormField id={id('country')} label="Kraj" error={errors.country?.message}>
            <Input id={id('country')} {...register('country')} />
          </FormField>
        </div>
      </FormSection>
    </div>
  )
}
